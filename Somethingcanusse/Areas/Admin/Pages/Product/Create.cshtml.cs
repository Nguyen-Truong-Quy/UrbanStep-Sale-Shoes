using ComputerSales.Application.UseCaseDTO.Product_DTO;
using ComputerSales.Domain.Entity.EProduct;
using ComputerSales.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Areas.Admin.Pages.Product
{
    [Authorize(Roles = "admin")]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;

        [BindProperty]
        public ProductDTOInput Input { get; set; } = new ProductDTOInput(
            ShortDescription: string.Empty,
            Status: 0,
            AccessoriesID: 0,
            ProviderID: 0,
            Slug: string.Empty,
            SKU: null
        );

        public SelectList? ProviderList { get; set; }
        public SelectList? AccessoriesList { get; set; }
        public SelectList? StatusList { get; set; }

        public CreateModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task OnGetAsync(CancellationToken ct = default)
        {
            await LoadLookupsAsync(ct);
        }

        public async Task<IActionResult> OnPostAsync(CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync(ct, Input.ProviderID, Input.AccessoriesID, Input.Status);
                return Page();
            }

            var finalSku = await EnsureFinalSkuAsync(Input.SKU, ct);

            if (finalSku == null)
            {
                ModelState.AddModelError("Input.SKU", "Mã SKU này đã tồn tại, vui lòng nhập mã khác.");
                await LoadLookupsAsync(ct, Input.ProviderID, Input.AccessoriesID, Input.Status);
                return Page();
            }

            var product = ComputerSales.Domain.Entity.EProduct.Product.Create(
                accessoriesId: Input.AccessoriesID,
                providerId: Input.ProviderID,
                shortDescription: Input.ShortDescription,
                sku: finalSku,
                slug: Input.Slug
            );

            _db.Products.Add(product);
            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch
            {
                await LoadLookupsAsync(ct, Input.ProviderID, Input.AccessoriesID, Input.Status);
                ModelState.AddModelError(string.Empty, "Có lỗi khi lưu dữ liệu.");
                return Page();
            }

            TempData["Success"] = $"✅ Đã tạo sản phẩm mới ({finalSku}) thành công!";
            return Redirect("/Admin/Product/Index");
        }

        private async Task LoadLookupsAsync(
            CancellationToken ct = default,
            long? selectedProviderId = null,
            long? selectedAccessoriesId = null,
            int? selectedStatus = null)
        {
            var providers = await _db.Providers.AsNoTracking()
                .Select(x => new { x.ProviderID, x.ProviderName }).ToListAsync(ct);
            var accessories = await _db.accessories.AsNoTracking()
                .Select(x => new { x.AccessoriesID, x.Name }).ToListAsync(ct);

            ProviderList = new SelectList(providers, "ProviderID", "ProviderName", selectedProviderId);
            AccessoriesList = new SelectList(accessories, "AccessoriesID", "Name", selectedAccessoriesId);
            StatusList = new SelectList(new[]
            {
                new { Value = (int)ProductStatus.Inactive, Text = nameof(ProductStatus.Inactive) },
                new { Value = (int)ProductStatus.Active,   Text = nameof(ProductStatus.Active) }
            }, "Value", "Text", selectedStatus);
        }

        private async Task<string?> EnsureFinalSkuAsync(string? inputSku, CancellationToken ct)
        {
            string finalSku;

            // 1) Nếu SKU trống -> tự sinh
            if (string.IsNullOrWhiteSpace(inputSku))
            {
                var lastId = await _db.Products
                                      .AsNoTracking()
                                      .MaxAsync(p => (int?)p.ProductID, ct) ?? 0;
                finalSku = $"SKU_{10000 + lastId + 1}";
            }
            else
            {
                // 2) Có nhập -> chuẩn hóa
                finalSku = inputSku.Trim();

                // 3) Kiểm tra trùng
                var exists = await _db.Products
                                      .AsNoTracking()
                                      .AnyAsync(p => p.SKU == finalSku, ct);
                if (exists)
                    return null; // báo trùng
            }

            return finalSku; // hợp lệ
        }
    }
}

