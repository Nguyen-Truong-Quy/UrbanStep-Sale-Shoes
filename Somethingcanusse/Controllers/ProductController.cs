using ComputerSales.Application.UseCase.Product_UC;
using ComputerSales.Application.UseCase.ProductVariant_UC;
using ComputerSales.Domain.Entity.EProduct;
using ComputerSales.Domain.Entity.EVariant;
using ComputerSales.Infrastructure.Persistence;
using ComputerSalesProject_MVC.Models;
using ComputerSalesProject_MVC.Models.Product_ViewModel;
using ComputerSalesProject_MVC.Models.ProductVariant;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly CreateProduct_UC _createUC;
        private readonly GetByIdProductVariant_UC _getByIdProductVariantUC;

        public ProductController(
            CreateProduct_UC createUC,
            AppDbContext context,
            GetByIdProductVariant_UC getByIdProductVariantUC)
        {
            _createUC = createUC;
            _context = context;
            _getByIdProductVariantUC = getByIdProductVariantUC;
        }

        // ======================== PRODUCT DETAILS ======================== //
        [HttpGet("/product/details/{id:int}")]
        public async Task<IActionResult> Details(int id, int? variantId = null, CancellationToken ct = default)
        {
            if (id <= 0) return BadRequest("Invalid product ID.");

            var now = DateTime.Now;

            // Load product + tất cả variant + giá + ảnh + option
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.ProductVariants)
                    .ThenInclude(v => v.VariantPrices)
                .Include(p => p.ProductVariants)
                    .ThenInclude(v => v.VariantImages)
                .Include(p => p.ProductVariants)
                    .ThenInclude(v => v.VariantOptionValues)
                        .ThenInclude(vo => vo.OptionalValue)
                            .ThenInclude(ov => ov.OptionType)
                .FirstOrDefaultAsync(p => p.ProductID == id && !p.IsDeleted, ct);

            if (product == null) return NotFound("Product not found.");

            // Lọc chỉ lấy Variant đang Active
            var variants = product.ProductVariants
                .Where(v => v.Status == VariantStatus.Active)
                .ToList();

            if (!variants.Any())
                return NotFound("No active variants available.");

            // Nếu có variantId trên URL thì ưu tiên chọn
            ProductVariant selectedVariant = null;

            //kiểm tra variantId có hợp lệ không
            if (variantId.HasValue)
            {
                selectedVariant = variants.FirstOrDefault(v => v.Id == variantId.Value);
            }

            // Nếu không có hoặc không tìm thấy → chọn theo logic mặc định
            if (selectedVariant == null)
            {
                selectedVariant = variants
                    .OrderByDescending(v => v.VariantPrices.Any())
                    .ThenByDescending(v => v.Quantity) // ưu tiên còn hàng
                    .First();
            }

            // Tính giá hiệu lực cho variant đang chọn
            var effectivePrice = GetEffectivePrice(selectedVariant.VariantPrices, now);
            var (displayPrice, displayOld, currency) = ResolveDisplayPrice(effectivePrice, now);

            // tạo viewmodel cho product detail
            var vm = new ProductDetailViewModel
            {
                //thông tin cơ bản product
                ProductId = product.ProductID,      
                SKU = product.SKU ?? string.Empty,
                Slug = product.Slug ?? "Unnamed Product",
                ShortDescription = product.ShortDescription ?? string.Empty,
                
                //lấy trạng thái
                Status = product.Status,
                IsDeleted = product.IsDeleted,

                //lấy thông tin danh mục và nhà cung cấp
                AccessoriesID = product.AccessoriesID,
                ProviderID = product.ProviderID,

                //lấy thông tin của Variant được chọn
                VariantId = selectedVariant.Id,
                VariantSku = selectedVariant.SKU ?? string.Empty,
                Quantity = selectedVariant.Quantity,

                //lấy thông tin giá , thời gian hiệu lực
                Currency = currency,
                Price = displayPrice,
                OldPrice = displayOld,

                CurrentPriceRaw = effectivePrice == null ? null : new PriceRowVM
                {
                    Id = effectivePrice.Id,
                    Currency = effectivePrice.Currency ?? "VND",
                    Price = effectivePrice.Price,
                    DiscountPrice = effectivePrice.DiscountPrice,
                    Status = effectivePrice.Status,
                    ValidFrom = effectivePrice.ValidFrom,
                    ValidTo = effectivePrice.ValidTo
                },

                PriceHistory = selectedVariant.VariantPrices
                    .OrderByDescending(p => p.Id)
                    .Select(p => new PriceRowVM
                    {
                        Id = p.Id,
                        Currency = p.Currency ?? "VND",
                        Price = p.Price,
                        DiscountPrice = p.DiscountPrice,
                        Status = p.Status,
                        ValidFrom = p.ValidFrom,
                        ValidTo = p.ValidTo
                    })
                    .ToList(),

                Images = selectedVariant.VariantImages
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url ?? "/images/placeholder.svg")
                    .ToList()
            };

            //kiểm tra nếu không có ảnh thì thêm ảnh placeholder
            if (!vm.Images.Any())
            {
                vm.Images.Add("/images/placeholder.svg");
            }

            //lấy những optionvalue thuộc product để hiển thị nhóm option
            var productOptionTypes = await _context.productOptionTypes
                .AsNoTracking()
                .Where(pot => pot.ProductId == product.ProductID)
                .Select(pot => new { pot.OptionTypeId, pot.OptionType.Name })
                .ToListAsync(ct);

            var optionTypeIds = productOptionTypes.Select(t => t.OptionTypeId).ToList();

            var allOptionalValues = await _context.optionalValues
                .AsNoTracking()
                .Where(ov => optionTypeIds.Contains(ov.OptionTypeId))
                .OrderBy(ov => ov.SortOrder)
                .Select(ov => new
                {
                    ov.OptionTypeId,
                    ov.Value,
                    ov.Id,
                    ov.SortOrder,
                    ov.Price
                })
                .ToListAsync(ct);

            var optionalValuesByType = allOptionalValues
                .GroupBy(ov => ov.OptionTypeId)
                .ToDictionary(g => g.Key, g => g.ToList());

            vm.OptionGroups = productOptionTypes.Select(t => new OptionGroupVM
            {
                Name = t.Name ?? "Unknown Option",
                Items = optionalValuesByType.TryGetValue(t.OptionTypeId, out var values)
                    ? values.Select(ov => new OptionItemVM
                    {
                        OptionalValueId = ov.Id,
                        Label = ov.Value ?? "Unknown Value",
                        Price = ov.Price, // Price là decimal (không nullable)
                        Selected = selectedVariant.VariantOptionValues
                            .Any(sel => sel.OptionalValue.OptionTypeId == t.OptionTypeId
                                     && sel.OptionalValue.Value == ov.Value),
                        Disabled = !variants.Any(v =>
                            v.VariantOptionValues.Any(o =>
                                o.OptionalValue.OptionTypeId == t.OptionTypeId &&
                                o.OptionalValue.Value == ov.Value))
                    }).ToList()
                    : new List<OptionItemVM>()
            }).ToList();

          
            vm.Variants = variants.Select(v =>
            {
                var effPrice = GetEffectivePrice(v.VariantPrices, now);
                var (price, old, _) = ResolveDisplayPrice(effPrice, now);

                return new VariantSummaryVM
                {
                    VariantId = v.Id,
                    SKU = v.SKU ?? string.Empty,
                    Quantity = v.Quantity,
                    VariantName = v.VariantName ?? "Unnamed Variant",
                    Price = price,
                    OldPrice = old
                };
            }).ToList();

            //thông tin mô tả sản phẩm
            vm.OverviewBlocks = await _context.productOverviews
                .AsNoTracking()
                .Where(o => o.ProductId == product.ProductID)
                .Select(o => new OverviewBlockVM
                {
                    ProductOverviewId = o.ProductOverviewId,
                    TextContent = o.TextContent ?? string.Empty
                })
                .ToListAsync(ct);

            return View("Details", vm);
        }
        private static VariantPrice? GetEffectivePrice(IEnumerable<VariantPrice> prices, DateTime now)
        {
            if (prices == null) return null;

            var list = prices.ToList();
            if (!list.Any()) return null;

            // Giá còn hiệu lực
            var active = list
                .Where(vp =>
                    vp.Status == PriceStatus.Active &&
                    (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                    (vp.ValidTo == null || vp.ValidTo >= now))
                .OrderByDescending(vp => vp.ValidFrom ?? DateTime.MinValue)
                .FirstOrDefault();

            if (active != null)
                return active;

            // Fallback: bản ghi mới nhất (dù hết hạn), reset discount
            var fallback = list
                .OrderByDescending(vp => vp.Id)
                .FirstOrDefault();

            if (fallback == null) return null;

            return new VariantPrice
            {
                Id = fallback.Id,
                VariantId = fallback.VariantId,
                Currency = fallback.Currency,
                Price = fallback.Price,
                DiscountPrice = 0m, // bỏ discount khi đã hết hiệu lực
                Status = fallback.Status,
                ValidFrom = fallback.ValidFrom,
                ValidTo = fallback.ValidTo
            };
        }

        private static (decimal price, decimal? oldPrice, string currency) 
            ResolveDisplayPrice(VariantPrice? row, DateTime now)
        {
            if (row == null) return (0m, null, "VND");

            var currency = string.IsNullOrWhiteSpace(row.Currency) ? "VND" : row.Currency;

            // Nếu không có giảm giá
            if (row.DiscountPrice <= 0m)
                return (row.Price, null, currency);

            // Discount <= 100 → giảm % (ví dụ 10 = 10%)
            if (row.DiscountPrice <= 100m)
            {
                var final = Math.Round(
                    row.Price * (1m - row.DiscountPrice / 100m),
                    0,
                    MidpointRounding.AwayFromZero
                );
                return (final, row.Price, currency);
            }

            // Discount > 100 → discount là giá sau giảm
            var newPrice = row.DiscountPrice;
            var oldPrice = row.Price > newPrice ? row.Price : (decimal?)null;
            return (newPrice, oldPrice, currency);
        }



        [HttpGet("/product/variant-images/{variantId:int}")]
        [ResponseCache(Duration = 30, Location = ResponseCacheLocation.Client, NoStore = false)]
        public async Task<IActionResult> GetVariantImages([FromRoute] int variantId, CancellationToken ct)
        {
            if (variantId <= 0) return BadRequest("Invalid variant ID.");

            var images = await _context.variantImages
                .AsNoTracking()
                .Where(x => x.VariantId == variantId)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .Select(x => new VariantImageVM
                {
                    Id = x.Id,
                    Url = x.Url ?? "/images/placeholder.svg",
                    SortOrder = x.SortOrder,
                    DescriptionImg = x.DescriptionImg ?? "No description"
                })
                .ToListAsync(ct);

            if (images.Count == 0)
            {
                images.Add(new VariantImageVM
                {
                    Url = "/images/placeholder.svg",
                    SortOrder = 0,
                    DescriptionImg = "No image"
                });
            }

            return Ok(images);
        }



        //lấy những sản phẩm bán nhiều nhất theo Order -> OrderDetail -> ProductVariant
        public async Task<IActionResult> BestSellingVariants(int count = 8)
        {
            if (count <= 0 || count > 50) count = 8;
            var now = DateTime.Now;

            // Lấy top variant bán chạy (Id + TotalSold)
            var top = await _context.OrderDetails
                .Where(od => od.ProductVariantID != 0)
                .GroupBy(od => od.ProductVariantID)
                .Select(g => new
                {
                    VariantId = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(count)
                .ToListAsync();

            var variantIds = top.Select(x => x.VariantId).ToList();

            // Load đầy đủ thông tin variant tương ứng
            var variants = await _context.productVariants
                .AsNoTracking()
                .Include(v => v.Product)
                .Include(v => v.VariantPrices)
                .Include(v => v.VariantImages.OrderBy(i => i.SortOrder))
                .Where(v => variantIds.Contains(v.Id) &&
                            v.Status == VariantStatus.Active &&
                            !v.Product.IsDeleted)
                .ToListAsync();

            var joined = top
                .Join(variants,
                    t => t.VariantId,
                    v => v.Id,
                    (t, v) => new { t.TotalSold, Variant = v })
                .ToList();

            var bestSellingVariants = joined.Select(x =>
            {
                var effPrice = GetEffectivePrice(x.Variant.VariantPrices, now);
                var (price, oldPrice, currency) = ResolveDisplayPrice(effPrice, now);

                return new
                {
                    x.Variant.Id,
                    x.Variant.SKU,
                    VariantName = x.Variant.VariantName ?? "Unnamed Variant",
                    ProductName = x.Variant.Product.ShortDescription ?? x.Variant.Product.Slug ?? "Unnamed Product",
                    Price = price,
                    OldPrice = oldPrice,
                    Currency = currency,
                    Images = x.Variant.VariantImages.Select(i => new
                    {
                        Url = i.Url ?? "/images/placeholder.svg",
                        i.DescriptionImg,
                        i.SortOrder
                    }).ToList(),
                    x.TotalSold
                };
            }).ToList();

            return PartialView("_BestSellingVariants", bestSellingVariants);
        }

        [HttpGet("/product/search")]
        public async Task<IActionResult> Search(
    string? keyword,
    long? selectedCategoryId,
    long? selectedProviderId,
    int? minPrice,
    int? maxPrice,
    List<int>? options,
    CancellationToken ct = default)
        {
            var query = _context.productVariants
                .Include(v => v.Product)
                .Include(v => v.VariantPrices)
                .Include(v => v.VariantOptionValues)
                    .ThenInclude(o => o.OptionalValue)
                .AsQueryable();

            // FILTER keyword
            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(v => v.Product.ShortDescription.Contains(keyword));

            // FILTER category
            if (selectedCategoryId.HasValue)
                query = query.Where(v => v.Product.AccessoriesID == selectedCategoryId.Value);

            // FILTER provider
            if (selectedProviderId.HasValue)
                query = query.Where(v => v.Product.ProviderID == selectedProviderId.Value);

            // FILTER price
            if (minPrice.HasValue)
                query = query.Where(v => v.VariantPrices.Any(p => p.Price >= minPrice.Value));

            if (maxPrice.HasValue)
                query = query.Where(v => v.VariantPrices.Any(p => p.Price <= maxPrice.Value));

            // FILTER options
            if (options != null && options.Any())
            {
                foreach (var opt in options)
                {
                    query = query.Where(v =>
                        v.VariantOptionValues.Any(x => x.OptionalValueId == opt)
                    );
                }
            }

            var results = await query
                .AsNoTracking()
                .Include(v => v.VariantPrices)
                .ToListAsync(ct);

            var now = DateTime.Now;
            // Map to ViewModel - sử dụng GetEffectivePrice để có fallback khi giá hết hạn
            var model = results.Select(v =>
            {
                var effectivePrice = GetEffectivePrice(v.VariantPrices, now);
                var (displayPrice, _, _) = ResolveDisplayPrice(effectivePrice, now);
                return new ProductCardVM
                {
                    ProductId = (int)v.ProductId,
                    VariantId = v.Id,
                    Name = v.Product.ShortDescription ?? v.VariantName,
                    Price = displayPrice,
                    ImageUrl = v.VariantImages.FirstOrDefault()?.Url ?? "/images/placeholder.svg"
                };
            }).ToList();


            return View("Search", model);
        }

    }
}
