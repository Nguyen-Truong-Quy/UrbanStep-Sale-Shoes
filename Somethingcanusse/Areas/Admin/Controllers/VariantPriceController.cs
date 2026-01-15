using ComputerSales.Application.UseCase.VariantPrice_UC;
using ComputerSales.Application.UseCaseDTO.VariantPrice_DTO.VariantPriceInput_Output;
using ComputerSales.Domain.Entity.EVariant;
using ComputerSales.Infrastructure.Persistence;
using ComputerSalesProject_MVC.Areas.Admin.Models.NewFolder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    [Area("Admin")]
    [Route("Admin/[controller]")]
    public class VariantPriceController : Controller
    {
        private readonly AppDbContext _db;
        private readonly CreateVariantPrice_UC _create;
        private readonly UpdateVariantPrice_UC _update;
        private readonly GetByIdVariantPrice_UC _get;
        private readonly DeleteVariantPrice_UC _delete;

        public VariantPriceController(
            AppDbContext db,
            CreateVariantPrice_UC create,
            UpdateVariantPrice_UC update,
            GetByIdVariantPrice_UC get,
            DeleteVariantPrice_UC delete)
        {
            _db = db;
            _create = create;
            _update = update;
            _get = get;
            _delete = delete;
        }

        // ============================ INDEX ============================
        [HttpGet("Index/{variantId:int}")]
        public async Task<IActionResult> IndexVariantPrice(int variantId, CancellationToken ct)
        {
            var variant = await _db.productVariants
                .AsNoTracking()
                .Where(v => v.Id == variantId)
                .Select(v => new ProductVariantDetailVM
                {
                    Id = v.Id,
                    ProductId = v.ProductId,
                    SKU = v.SKU,
                    VariantName = v.VariantName,
                    Quantity = v.Quantity,
                    Status = v.Status,
                    HasPrice = v.VariantPrices.Any()
                })
                .FirstOrDefaultAsync(ct);

            if (variant == null) return NotFound();

            var price = await _db.variantPrices
                .AsNoTracking()
                .Where(p => p.VariantId == variantId)
                .OrderByDescending(p => p.Id)   // ✔ FIX: thay CreatedAt -> Id
                .FirstOrDefaultAsync(ct);

            ViewBag.Price = price;
            return View(variant);
        }

        // ============================ CREATE ============================
        [HttpGet("CreateVariantPrice/{variantId:int}")]
        public IActionResult CreateVariantPrice(int variantId)
        {
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PriceStatus)));
            return View(new VariantPriceInputDTO(variantId, "VND", 0, 0, PriceStatus.Active, null, null));
        }

        [HttpPost("CreateVariantPrice")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVariantPrice(VariantPriceInputDTO input, CancellationToken ct)
        {
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PriceStatus)));

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "⚠️ Dữ liệu không hợp lệ.";
                return View(input);
            }

            if (input.Price <= 0)
            {
                ModelState.AddModelError("Price", "Giá phải lớn hơn 0.");
                return View(input);
            }

            if (input.DiscountPrice < 0)
            {
                ModelState.AddModelError("DiscountPrice", "Giá giảm phải >= 0.");
                return View(input);
            }

            if (input.DiscountPrice > input.Price)
            {
                input = input with { DiscountPrice = 0 };
                TempData["Warning"] = "⚠️ Giá giảm không được lớn hơn giá gốc.";
            }

            try
            {
                var result = await _create.HandleAsync(input, ct);

                if (result == null)
                {
                    TempData["Error"] = "Không tạo được giá.";
                    return View(input);
                }

                TempData["Success"] = "Thêm giá thành công.";
                return RedirectToAction("IndexVariantPrice", new { variantId = input.VariantId });
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = ex.Message;
                return View(input);
            }
        }

        // ============================ UPDATE ============================
        [HttpGet("Update/{id:int}")]
        public async Task<IActionResult> UpdateVariantPrice(int id, CancellationToken ct)
        {
            var rs = await _get.HandleAsync(id, ct);
            if (rs == null) return NotFound();

            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PriceStatus)));
            return View(rs);
        }

        [HttpPost("Update/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVariantPrice(int id, VariantPriceOutputDTO input, CancellationToken ct)
        {
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PriceStatus)));

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "⚠️ Dữ liệu không hợp lệ.";
                return View(input);
            }

            var updated = await _update.HandleAsync(
                id,
                new VariantPriceInputDTO(
                    input.VariantId,
                    input.Currency,
                    input.Price,
                    input.DiscountPrice,
                    input.Status,
                    input.ValidFrom,
                    input.ValidTo
                ),
                ct
            );

            if (updated == null)
            {
                TempData["Error"] = "Không cập nhật được giá.";
                return View(input);
            }

            TempData["Success"] = "Cập nhật giá thành công.";
            return RedirectToAction("IndexVariantPrice", new { variantId = input.VariantId });
        }

        // ============================ DELETE ============================
        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> DeleteVariantPrice(int id, CancellationToken ct)
        {
            var rs = await _get.HandleAsync(id, ct);
            if (rs == null) return NotFound();
            return View(rs);
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var price = await _db.variantPrices
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            var variantId = price?.VariantId ?? 0;

            var ok = await _delete.HandleAsync(id, ct);
            if (ok == null) return NotFound();

            TempData["Success"] = "Xóa giá thành công.";
            return RedirectToAction("IndexVariantPrice", new { variantId });
        }
    }
}
