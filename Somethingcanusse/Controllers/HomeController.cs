using ComputerSales.Domain.Entity.EProduct;
using ComputerSales.Domain.Entity.EVariant;
using ComputerSales.Infrastructure.Persistence;
using ComputerSalesProject_MVC.Models;
using ComputerSalesProject_MVC.Models.Product_ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.UtcNow;
            // Lấy danh sách cho lưới dưới (Featured/Popular/…)
             var featured = await _context.Products
                .AsNoTracking()
                .Where(p => p.Status == ProductStatus.Active && !p.IsDeleted)
                .OrderByDescending(p => p.ProductID)
                .Take(12)
                .Select(p => new ProductCardVM
                {
                    ProductId = (int)p.ProductID,
                    SKU = p.SKU,
                    Name = string.IsNullOrEmpty(p.ShortDescription) ? p.Slug : p.ShortDescription,
                    ShortDescription = p.ShortDescription ?? "",
                    // Ưu tiên giá còn hiệu lực (Active + trong khoảng thời gian), nếu không có thì fallback về giá mới nhất
                    Price = p.ProductVariants.SelectMany(v => v.VariantPrices)
                             .Where(vp => vp.Status == PriceStatus.Active &&
                                          (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                          (vp.ValidTo == null || vp.ValidTo >= now))
                             .OrderByDescending(vp => vp.ValidFrom)
                             .Select(vp => vp.Price)
                             .FirstOrDefault() 
                             ?? p.ProductVariants.SelectMany(v => v.VariantPrices)
                                .OrderByDescending(vp => vp.Id)
                                .Select(vp => vp.Price)
                                .FirstOrDefault(),
                    DiscountPrice = p.ProductVariants.SelectMany(v => v.VariantPrices)
                             .Where(vp => vp.Status == PriceStatus.Active &&
                                          (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                          (vp.ValidTo == null || vp.ValidTo >= now) &&
                                          vp.DiscountPrice > 0)
                             .OrderByDescending(vp => vp.ValidFrom)
                             .Select(vp => vp.DiscountPrice).FirstOrDefault(),
                    Images = p.ProductVariants.SelectMany(v => v.VariantImages)
                             .OrderBy(i => i.SortOrder).Select(i => i.Url).Distinct().Take(4).ToList(),
                    Variants = p.ProductVariants.Select(v => new VariantVM
                    {
                        VariantId = v.Id,
                        SKU = v.SKU,
                        Quantity = v.Quantity,
                        // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                        Price = v.VariantPrices
                            .Where(vp => vp.Status == PriceStatus.Active &&
                                         (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                         (vp.ValidTo == null || vp.ValidTo >= now))
                            .OrderByDescending(vp => vp.ValidFrom)
                            .Select(vp => (decimal?)vp.Price).FirstOrDefault()
                            ?? v.VariantPrices
                               .OrderByDescending(vp => vp.Id)
                               .Select(vp => (decimal?)vp.Price).FirstOrDefault(),
                        DiscountPrice = v.VariantPrices
                            .Where(vp => vp.Status == PriceStatus.Active &&
                                         (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                         (vp.ValidTo == null || vp.ValidTo >= now) &&
                                         vp.DiscountPrice > 0)
                            .OrderByDescending(vp => vp.ValidFrom)
                            .Select(vp => (decimal?)vp.DiscountPrice).FirstOrDefault(),
                        Images = v.VariantImages.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList()
                    }).ToList()
                })
                .ToListAsync();

            // Lấy danh sách "Sản phẩm mới" cho block trên
            var newArrivals = await _context.Products
                .AsNoTracking()
                .Where(p => p.Status == ProductStatus.Active && !p.IsDeleted)
                .OrderByDescending(p => p.ProductID)
                .Take(12)
                .Select(p => new ProductListItemVM
                {
                    ProductId = (int)p.ProductID,
                    SKU = p.SKU,
                    Title = string.IsNullOrEmpty(p.ShortDescription) ? p.Slug : p.ShortDescription,
                    Slug = p.Slug,
                    ImageUrl = p.ProductVariants.SelectMany(v => v.VariantImages)
                               .OrderBy(i => i.SortOrder).Select(i => i.Url)
                               .FirstOrDefault() ?? "/images/placeholder.svg",
                    // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                    Currency = p.ProductVariants.SelectMany(v => v.VariantPrices)
                               .Where(vp => vp.Status == PriceStatus.Active &&
                                            (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                            (vp.ValidTo == null || vp.ValidTo >= now))
                               .OrderByDescending(vp => vp.ValidFrom)
                               .Select(vp => vp.Currency)
                               .FirstOrDefault()
                               ?? p.ProductVariants.SelectMany(v => v.VariantPrices)
                                  .OrderByDescending(vp => vp.Id)
                                  .Select(vp => vp.Currency)
                                  .FirstOrDefault() ?? "$",
                    Price = p.ProductVariants.SelectMany(v => v.VariantPrices)
                               .Where(vp => vp.Status == PriceStatus.Active &&
                                            (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                            (vp.ValidTo == null || vp.ValidTo >= now))
                               .OrderByDescending(vp => vp.ValidFrom)
                               .Select(vp => vp.DiscountPrice > 0 ? vp.DiscountPrice : vp.Price)
                               .FirstOrDefault()
                               ?? p.ProductVariants.SelectMany(v => v.VariantPrices)
                                  .OrderByDescending(vp => vp.Id)
                                  .Select(vp => vp.Price)
                                  .FirstOrDefault(),
                    OldPrice = p.ProductVariants.SelectMany(v => v.VariantPrices)
                               .Where(vp => vp.Status == PriceStatus.Active &&
                                            (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                            (vp.ValidTo == null || vp.ValidTo >= now) &&
                                            vp.DiscountPrice > 0)
                               .OrderByDescending(vp => vp.ValidFrom)
                               .Select(vp => vp.Price).FirstOrDefault(),
                    VariantCount = p.ProductVariants.Count(),
                    IsNew = true,
                    FreeShip = true
                })
                .ToListAsync();
            // 🧠 Lấy 8 biến thể bán chạy nhất
            var bestSellingVariants = await _context.OrderDetails
                .Where(od => od.ProductVariantID != 0)
                .GroupBy(od => od.ProductVariantID)
                .Select(g => new
                {
                    VariantID = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(8)
                .Join(
                    _context.productVariants
                        .Include(v => v.Product)
                        .Include(v => v.VariantPrices)
                        .Include(v => v.VariantImages.OrderBy(i => i.SortOrder)),
                    best => best.VariantID,
                    variant => variant.Id,
                    (best, variant) => new { variant, best.TotalSold }
                )
                .Where(x => x.variant.Status == VariantStatus.Active && !x.variant.Product.IsDeleted && x.variant.Product.Status == ProductStatus.Active)
                .Select(x => new ProductCardVM
                {
                    ProductId = (int)x.variant.ProductId,
                    SKU = x.variant.SKU,
                    Name = x.variant.VariantName,
                    ShortDescription = x.variant.Product.ShortDescription,
                    // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                    Price = x.variant.VariantPrices
                        .Where(p => p.Status == PriceStatus.Active &&
                                     (p.ValidFrom == null || p.ValidFrom <= now) &&
                                     (p.ValidTo == null || p.ValidTo >= now))
                        .OrderByDescending(p => p.ValidFrom)
                        .Select(p => p.DiscountPrice > 0 ? p.DiscountPrice : p.Price)
                        .FirstOrDefault()
                        ?? x.variant.VariantPrices
                           .OrderByDescending(p => p.Id)
                           .Select(p => p.Price)
                           .FirstOrDefault(),
                    DiscountPrice = x.variant.VariantPrices
                        .Where(p => p.Status == PriceStatus.Active &&
                                     (p.ValidFrom == null || p.ValidFrom <= now) &&
                                     (p.ValidTo == null || p.ValidTo >= now) &&
                                     p.DiscountPrice > 0)
                        .OrderByDescending(p => p.ValidFrom)
                        .Select(p => p.DiscountPrice)
                        .FirstOrDefault(),
                    SelectedVariantId = x.variant.Id,
                    Images = x.variant.VariantImages.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList()
                })
                .ToListAsync();


            var vm = new HomeIndexVM
            {
                Featured = featured,
                NewArrivals = newArrivals,
                BestSellingVariants = bestSellingVariants
            };

            return View(vm);
        }

        [HttpGet("/search")]
        public async Task<IActionResult> Searching(string? q, int page = 1, int pageSize = 24, CancellationToken ct = default)
        {
            q = (q ?? "").Trim();
            var terms = q.Length == 0 ? Array.Empty<string>() :
                        q.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var now = DateTime.UtcNow;

            // Base + Accessories (KHÔNG lọc theo giá)
            var baseQuery =
                from p in _context.Products.AsNoTracking()
                join a in _context.accessories.AsNoTracking()
                    on p.AccessoriesID equals a.AccessoriesID into gj
                from acc in gj.DefaultIfEmpty()
                select new { p, AccName = acc != null ? acc.Name : null };

            // Relevance: cộng điểm nếu trùng SKU / Slug / Accessories.Name
            var scored = baseQuery.Select(x => new
            {
                x.p.ProductID,
                x.p.SKU,
                x.p.Slug,
                x.p.ShortDescription,
                x.AccName,
                Score = 0
            });

            foreach (var t in terms)
            {
                var term = t;
                scored = scored.Select(s => new
                {
                    s.ProductID,
                    s.SKU,
                    s.Slug,
                    s.ShortDescription,
                    s.AccName,
                    Score = s.Score
                          + (EF.Functions.Like(s.SKU, $"%{term}%") ? 6 : 0)
                          + (EF.Functions.Like(s.Slug, $"%{term}%") ? 8 : 0)
                          + (EF.Functions.Like(s.AccName ?? "", $"%{term}%") ? 10 : 0)
                });
            }

            // Nếu không nhập gì: trả rỗng (hoặc bạn muốn trả tất cả thì bỏ where)
            if (terms.Length == 0)
                return View(new List<ProductCardVM>());

            var filtered = scored.Where(s => s.Score > 0);

            // Phân trang + sort theo relevance
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 12, 60);

            var pageQuery = filtered
                .OrderByDescending(s => s.Score)
                .ThenBy(s => s.Slug)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            // Map sang ProductCardVM (giá/ảnh/variants giống Index của bạn)
            var items = await
                (from s in pageQuery
                 join p in _context.Products.AsNoTracking() on s.ProductID equals p.ProductID
                 select new ProductCardVM
                 {
                     ProductId = (int)p.ProductID,
                     SKU = p.SKU,
                     Name = p.Slug,
                     ShortDescription = p.ShortDescription,

                     // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                     Price = p.ProductVariants.SelectMany(v => v.VariantPrices)
                              .Where(vp => vp.Status == PriceStatus.Active &&
                                           (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                           (vp.ValidTo == null || vp.ValidTo >= now))
                              .OrderByDescending(vp => vp.ValidFrom)
                              .Select(vp => vp.DiscountPrice > 0 ? vp.DiscountPrice : vp.Price)
                              .FirstOrDefault()
                              ?? p.ProductVariants.SelectMany(v => v.VariantPrices)
                                 .OrderByDescending(vp => vp.Id)
                                 .Select(vp => vp.Price)
                                 .FirstOrDefault(),
                     DiscountPrice = p.ProductVariants.SelectMany(v => v.VariantPrices)
                              .Where(vp => vp.Status == PriceStatus.Active &&
                                           (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                           (vp.ValidTo == null || vp.ValidTo >= now) &&
                                           vp.DiscountPrice > 0)
                              .OrderByDescending(vp => vp.ValidFrom)
                              .Select(vp => vp.DiscountPrice)
                              .FirstOrDefault(),

                     Images = p.ProductVariants
                            .SelectMany(v => v.VariantImages)
                            .OrderBy(i => i.SortOrder)
                            .Select(i => i.Url)
                            .ToList(),

                     Variants = p.ProductVariants
                            .Select(v => new VariantVM
                            {
                                VariantId = v.Id,
                                SKU = v.SKU,
                                Quantity = v.Quantity,
                                // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                                Price = v.VariantPrices
                                       .Where(vp => vp.Status == PriceStatus.Active &&
                                                    (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                                    (vp.ValidTo == null || vp.ValidTo >= now))
                                       .OrderByDescending(vp => vp.ValidFrom)
                                       .Select(vp => (decimal?)vp.Price)
                                       .FirstOrDefault()
                                       ?? v.VariantPrices
                                          .OrderByDescending(vp => vp.Id)
                                          .Select(vp => (decimal?)vp.Price)
                                          .FirstOrDefault() ?? 0m,

                                DiscountPrice = v.VariantPrices
                                        .Where(vp => vp.Status == PriceStatus.Active &&
                                                     (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                                     (vp.ValidTo == null || vp.ValidTo >= now) &&
                                                     vp.DiscountPrice > 0)
                                        .OrderByDescending(vp => vp.ValidFrom)
                                        .Select(vp => (decimal?)vp.DiscountPrice)
                                        .FirstOrDefault() ?? 0m,
                                Images = v.VariantImages.Select(vi => vi.Url).ToList()
                            }).ToList()
                 }).ToListAsync(ct);

            return View(items); // View = List<ProductCardVM>
        }
        public async Task<IActionResult> NewArrivals(int take = 12, int newBadgeTopN = 100)
        {
            var now = DateTime.UtcNow;

            // 1) Tính ngưỡng ProductID cho badge "Mới"
            //    Ngưỡng = ProductID của sản phẩm hạng N khi sắp xếp theo ID giảm dần.
            //    Nếu tổng sản phẩm < N -> DefaultIfEmpty(long.MinValue) => mọi sản phẩm đều >= ngưỡng (đều "Mới").
            if (newBadgeTopN < 0) newBadgeTopN = 0; // an toàn
            long thresholdId = long.MaxValue; // nếu N = 0 thì không sản phẩm nào được coi là "Mới"
            if (newBadgeTopN > 0)
            {
                thresholdId = await _context.Products
                    .AsNoTracking()
                    .OrderByDescending(p => p.ProductID)
                    .Skip(newBadgeTopN - 1)
                    .Select(p => p.ProductID)
                    .DefaultIfEmpty(long.MinValue)
                    .FirstAsync();
            }

            // 2) Lấy danh sách "mới nhất" theo ProductID giảm dần
            var items = await _context.Products
                .AsNoTracking()
                .Where(p => p.Status == ProductStatus.Active && !p.IsDeleted)
                .OrderByDescending(p => p.ProductID)   // coi ID lớn hơn là mới hơn
                .Take(take)
                .Select(p => new ProductListItemVM
                {
                    ProductId = (int)p.ProductID, // nếu trong domain là long, bạn có thể đổi VM sang long cho đồng bộ
                    SKU = p.SKU,
                    Title = string.IsNullOrEmpty(p.ShortDescription) ? p.Slug : p.ShortDescription,
                    Slug = p.Slug,

                    ImageUrl = p.ProductVariants
                        .SelectMany(v => v.VariantImages)
                        .OrderBy(i => i.SortOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault() ?? "/images/placeholder.svg",

                    // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                    Currency = p.ProductVariants
                        .SelectMany(v => v.VariantPrices)
                        .Where(vp => vp.Status == PriceStatus.Active &&
                                     (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                     (vp.ValidTo == null || vp.ValidTo >= now))
                        .OrderByDescending(vp => vp.ValidFrom)
                        .Select(vp => vp.Currency)
                        .FirstOrDefault()
                        ?? p.ProductVariants
                           .SelectMany(v => v.VariantPrices)
                           .OrderByDescending(vp => vp.Id)
                           .Select(vp => vp.Currency)
                           .FirstOrDefault() ?? "$",

                    // Giá cấp product: chọn dòng giá đang hiệu lực "mới nhất" trên mọi variant
                    Price = p.ProductVariants
                            .SelectMany(v => v.VariantPrices)
                            .Where(vp => vp.Status == PriceStatus.Active &&
                                         (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                         (vp.ValidTo == null || vp.ValidTo >= now))
                            .OrderByDescending(vp => vp.ValidFrom)
                            .Select(vp => vp.DiscountPrice > 0 ? vp.DiscountPrice : vp.Price)
                            .FirstOrDefault()
                            ?? p.ProductVariants
                               .SelectMany(v => v.VariantPrices)
                               .OrderByDescending(vp => vp.Id)
                               .Select(vp => vp.Price)
                               .FirstOrDefault(),

                    OldPrice = p.ProductVariants
                        .SelectMany(v => v.VariantPrices)
                        .Where(vp => vp.Status == PriceStatus.Active &&
                                     (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                     (vp.ValidTo == null || vp.ValidTo >= now) &&
                                     vp.DiscountPrice > 0)
                        .OrderByDescending(vp => vp.ValidFrom)
                        .Select(vp => vp.Price)
                        .FirstOrDefault(),

                    VariantCount = p.ProductVariants.Count(),

                    // 3) Đánh dấu "Mới" nếu ProductID >= ngưỡng
                    IsNew = p.ProductID >= thresholdId,
                    FreeShip = true
                })
                .ToListAsync();

            return View("NewArrivals", items);
        }

        [HttpGet]
        public async Task<IActionResult> FilterProducts(long? selectedCategoryId = null, long? selectedProviderId = null, string? priceRange = null, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            
            // Bắt đầu với query cơ bản
            var query = _context.Products.AsNoTracking().Where(p => p.Status == ProductStatus.Active && !p.IsDeleted);

            // Lọc theo Category (AccessoriesID)
            if (selectedCategoryId.HasValue && selectedCategoryId.Value > 0)
            {
                query = query.Where(p => p.AccessoriesID == selectedCategoryId.Value);
            }

            // Lọc theo Provider
            if (selectedProviderId.HasValue && selectedProviderId.Value > 0)
            {
                query = query.Where(p => p.ProviderID == selectedProviderId.Value);
            }

            // Lọc theo giá
            decimal? minPrice = null;
            decimal? maxPrice = null;
            
            if (!string.IsNullOrEmpty(priceRange))
            {
                var parts = priceRange.Split('-');
                if (parts.Length == 2)
                {
                    if (decimal.TryParse(parts[0], out var min))
                        minPrice = min;
                    if (decimal.TryParse(parts[1], out var max))
                        maxPrice = max;
                }
            }

            // Lấy danh sách sản phẩm với giá - ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
            var productsWithPrice = await query
                .Select(p => new
                {
                    Product = p,
                    CurrentPrice = p.ProductVariants
                        .SelectMany(v => v.VariantPrices)
                        .Where(vp => vp.Status == PriceStatus.Active &&
                                     (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                     (vp.ValidTo == null || vp.ValidTo >= now))
                        .OrderByDescending(vp => vp.ValidFrom)
                        .Select(vp => vp.DiscountPrice > 0 ? vp.DiscountPrice : vp.Price)
                        .FirstOrDefault()
                        ?? p.ProductVariants
                           .SelectMany(v => v.VariantPrices)
                           .OrderByDescending(vp => vp.Id)
                           .Select(vp => vp.Price)
                           .FirstOrDefault()
                })
                .ToListAsync(ct);

            // Lọc theo giá nếu có
            if (minPrice.HasValue || maxPrice.HasValue)
            {
                productsWithPrice = productsWithPrice
                    .Where(p => p.CurrentPrice > 0 &&
                                (!minPrice.HasValue || p.CurrentPrice >= minPrice.Value) &&
                                (!maxPrice.HasValue || p.CurrentPrice <= maxPrice.Value))
                    .ToList();
            }

            // Map sang ProductCardVM
            var filteredProducts = productsWithPrice
                .Select(x => new ProductCardVM
                {
                    ProductId = (int)x.Product.ProductID,
                    SKU = x.Product.SKU,
                    Name = string.IsNullOrEmpty(x.Product.ShortDescription) ? x.Product.Slug : x.Product.ShortDescription,
                    ShortDescription = x.Product.ShortDescription ?? "",
                    Price = x.CurrentPrice,
                    DiscountPrice = x.Product.ProductVariants
                        .SelectMany(v => v.VariantPrices)
                        .Where(vp => vp.Status == PriceStatus.Active &&
                                     (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                     (vp.ValidTo == null || vp.ValidTo >= now) &&
                                     vp.DiscountPrice > 0)
                        .OrderByDescending(vp => vp.ValidFrom)
                        .Select(vp => vp.DiscountPrice)
                        .FirstOrDefault(),
                    Images = x.Product.ProductVariants
                        .SelectMany(v => v.VariantImages)
                        .OrderBy(i => i.SortOrder)
                        .Select(i => i.Url)
                        .Distinct()
                        .Take(4)
                        .ToList(),
                    Variants = x.Product.ProductVariants.Select(v => new VariantVM
                    {
                        VariantId = v.Id,
                        SKU = v.SKU,
                        Quantity = v.Quantity,
                        // Ưu tiên giá còn hiệu lực, nếu không có thì fallback về giá mới nhất
                        Price = v.VariantPrices
                            .Where(vp => vp.Status == PriceStatus.Active &&
                                         (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                         (vp.ValidTo == null || vp.ValidTo >= now))
                            .OrderByDescending(vp => vp.ValidFrom)
                            .Select(vp => (decimal?)vp.Price)
                            .FirstOrDefault()
                            ?? v.VariantPrices
                               .OrderByDescending(vp => vp.Id)
                               .Select(vp => (decimal?)vp.Price)
                               .FirstOrDefault() ?? 0m,
                        DiscountPrice = v.VariantPrices
                            .Where(vp => vp.Status == PriceStatus.Active &&
                                         (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                         (vp.ValidTo == null || vp.ValidTo >= now) &&
                                         vp.DiscountPrice > 0)
                            .OrderByDescending(vp => vp.ValidFrom)
                            .Select(vp => (decimal?)vp.DiscountPrice)
                            .FirstOrDefault() ?? 0m,
                        Images = v.VariantImages.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList()
                    }).ToList()
                })
                .ToList();

            // Lấy dữ liệu cho trang chủ (giữ nguyên BestSellingVariants và NewArrivals)
            var bestSellingVariants = await _context.OrderDetails
                .Where(od => od.ProductVariantID != 0)
                .GroupBy(od => od.ProductVariantID)
                .Select(g => new
                {
                    VariantID = g.Key,
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(8)
                .Join(
                    _context.productVariants
                        .Include(v => v.Product)
                        .Include(v => v.VariantPrices.Where(p => p.Status == PriceStatus.Active))
                        .Include(v => v.VariantImages.OrderBy(i => i.SortOrder)),
                    best => best.VariantID,
                    variant => variant.Id,
                    (best, variant) => new { variant, best.TotalSold }
                )
                .Where(x => x.variant.Status == VariantStatus.Active && !x.variant.Product.IsDeleted && x.variant.Product.Status == ProductStatus.Active)
                .Select(x => new ProductCardVM
                {
                    ProductId = (int)x.variant.ProductId,
                    SKU = x.variant.SKU,
                    Name = x.variant.VariantName,
                    ShortDescription = x.variant.Product.ShortDescription,
                    Price = x.variant.VariantPrices.Select(p => p.DiscountPrice > 0 ? p.DiscountPrice : p.Price).FirstOrDefault(),
                    DiscountPrice = x.variant.VariantPrices.Select(p => p.DiscountPrice).FirstOrDefault(),
                    SelectedVariantId = x.variant.Id,
                    Images = x.variant.VariantImages.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList()
                })
                .ToListAsync(ct);

            var newArrivals = await _context.Products
                .AsNoTracking()
                .Where(p => p.Status == ProductStatus.Active && !p.IsDeleted)
                .OrderByDescending(p => p.ProductID)
                .Take(12)
                .Select(p => new ProductListItemVM
                {
                    ProductId = (int)p.ProductID,
                    SKU = p.SKU,
                    Title = string.IsNullOrEmpty(p.ShortDescription) ? p.Slug : p.ShortDescription,
                    Slug = p.Slug,
                    ImageUrl = p.ProductVariants.SelectMany(v => v.VariantImages)
                               .OrderBy(i => i.SortOrder).Select(i => i.Url)
                               .FirstOrDefault() ?? "/images/placeholder.svg",
                    Currency = p.ProductVariants.SelectMany(v => v.VariantPrices)
                               .Where(vp => (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                            (vp.ValidTo == null || vp.ValidTo >= now))
                               .OrderByDescending(vp => vp.ValidFrom)
                               .Select(vp => vp.Currency).FirstOrDefault() ?? "$",
                    Price = p.ProductVariants.SelectMany(v => v.VariantPrices)
                               .Where(vp => (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                            (vp.ValidTo == null || vp.ValidTo >= now))
                               .OrderByDescending(vp => vp.ValidFrom)
                               .Select(vp => vp.DiscountPrice > 0 ? vp.DiscountPrice : vp.Price)
                               .FirstOrDefault(),
                    OldPrice = p.ProductVariants.SelectMany(v => v.VariantPrices)
                               .Where(vp => (vp.ValidFrom == null || vp.ValidFrom <= now) &&
                                            (vp.ValidTo == null || vp.ValidTo >= now) &&
                                            vp.DiscountPrice > 0)
                               .OrderByDescending(vp => vp.ValidFrom)
                               .Select(vp => vp.Price).FirstOrDefault(),
                    VariantCount = p.ProductVariants.Count(),
                    IsNew = true,
                    FreeShip = true
                })
                .ToListAsync();

            var vm = new HomeIndexVM
            {
                Featured = filteredProducts,
                NewArrivals = newArrivals,
                BestSellingVariants = bestSellingVariants
            };

            ViewBag.SelectedCategoryId = selectedCategoryId;
            ViewBag.SelectedProviderId = selectedProviderId;
            ViewBag.PriceRange = priceRange;

            return View("Index", vm);
        }
    }
}
