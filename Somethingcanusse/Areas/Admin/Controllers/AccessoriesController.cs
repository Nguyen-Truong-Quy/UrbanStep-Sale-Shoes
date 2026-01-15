using ComputerSales.Domain.Entity.ECategory;
using ComputerSales.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class AccessoriesController : Controller
    {
        private readonly AppDbContext _db;

        public AccessoriesController(AppDbContext db)
        {
            _db = db;
        }

        // Index action đã được chuyển sang Razor Page: Areas/Admin/Pages/Accessories/Index.cshtml
        // [HttpGet]
        // public async Task<IActionResult> Index(string? q = null, CancellationToken ct = default)
        // {
        //     var query = _db.accessories.AsNoTracking();
        //
        //     if (!string.IsNullOrWhiteSpace(q))
        //     {
        //         query = query.Where(a => a.Name.Contains(q));
        //     }
        //
        //     var accessories = await query
        //         .OrderBy(a => a.Name)
        //         .Select(a => new
        //         {
        //             a.AccessoriesID,
        //             a.Name
        //         })
        //         .ToListAsync(ct);
        //
        //     ViewBag.Query = q;
        //     return View(accessories);
        // }

        // GET: Admin/Accessories/Details/{id}
        [HttpGet("{id:long}")]
        public async Task<IActionResult> Details(long id, CancellationToken ct = default)
        {
            var accessory = await _db.accessories
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AccessoriesID == id, ct);

            if (accessory == null)
            {
                TempData["Error"] = $"Không tìm thấy Accessories với ID #{id}.";
                return RedirectToAction(nameof(Index));
            }

            // Đếm số sản phẩm sử dụng accessories này
            var productCount = await _db.Products
                .AsNoTracking()
                .CountAsync(p => p.AccessoriesID == id && !p.IsDeleted, ct);

            ViewBag.ProductCount = productCount;
            return View(accessory);
        }

        // GET: Admin/Accessories/Create
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Accessories/Create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Accessories accessory, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(accessory);
            }

            if (string.IsNullOrWhiteSpace(accessory.Name))
            {
                ModelState.AddModelError("Name", "Tên Accessories không được để trống.");
                return View(accessory);
            }

            // Trim tên trước khi kiểm tra và lưu
            accessory.Name = accessory.Name.Trim();

            // Kiểm tra trùng tên
            var exists = await _db.accessories
                .AnyAsync(a => a.Name.ToLower() == accessory.Name.ToLower(), ct);

            if (exists)
            {
                ModelState.AddModelError("Name", "Tên Accessories này đã tồn tại.");
                return View(accessory);
            }

            try
            {
                _db.accessories.Add(accessory);
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi khi lưu dữ liệu. Vui lòng thử lại.");
                return View(accessory);
            }

            TempData["Success"] = $"Đã tạo Accessories \"{accessory.Name}\" thành công.";
            return RedirectToAction(nameof(Details), new { id = accessory.AccessoriesID });
        }

        // GET: Admin/Accessories/Edit/{id}
        [HttpGet("{id:long}/edit")]
        public async Task<IActionResult> Edit(long id, CancellationToken ct = default)
        {
            var accessory = await _db.accessories
                .FirstOrDefaultAsync(a => a.AccessoriesID == id, ct);

            if (accessory == null)
            {
                TempData["Error"] = $"Không tìm thấy Accessories với ID #{id}.";
                return RedirectToAction(nameof(Index));
            }

            return View(accessory);
        }

        // POST: Admin/Accessories/Edit/{id}
        [HttpPost("{id:long}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("AccessoriesID,Name")] Accessories accessory, CancellationToken ct = default)
        {
            if (id != accessory.AccessoriesID)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(accessory);
            }

            if (string.IsNullOrWhiteSpace(accessory.Name))
            {
                ModelState.AddModelError("Name", "Tên Accessories không được để trống.");
                return View(accessory);
            }

            // Trim tên trước khi kiểm tra và lưu
            accessory.Name = accessory.Name.Trim();

            // Kiểm tra trùng tên (trừ chính nó)
            var exists = await _db.accessories
                .AnyAsync(a => a.AccessoriesID != id && 
                              a.Name.ToLower() == accessory.Name.ToLower(), ct);

            if (exists)
            {
                ModelState.AddModelError("Name", "Tên Accessories này đã tồn tại.");
                return View(accessory);
            }

            try
            {
                var existing = await _db.accessories.FindAsync(new object[] { id }, ct);
                if (existing == null)
                {
                    TempData["Error"] = $"Không tìm thấy Accessories với ID #{id}.";
                    return RedirectToAction(nameof(Index));
                }

                existing.Name = accessory.Name;
                await _db.SaveChangesAsync(ct);

                TempData["Success"] = $"Đã cập nhật Accessories \"{accessory.Name}\" thành công.";
                return RedirectToAction(nameof(Details), new { id = id });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await AccessoriesExists(id, ct))
                {
                    TempData["Error"] = $"Accessories với ID #{id} không tồn tại.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Dữ liệu đã bị thay đổi bởi người khác. Vui lòng làm mới trang và thử lại.");
                return View(accessory);
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi khi cập nhật dữ liệu. Vui lòng thử lại.");
                return View(accessory);
            }
        }

        // GET: Admin/Accessories/Delete/{id}
        [HttpGet("{id:long}/delete")]
        public async Task<IActionResult> Delete(long id, CancellationToken ct = default)
        {
            var accessory = await _db.accessories
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AccessoriesID == id, ct);

            if (accessory == null)
            {
                TempData["Error"] = $"Không tìm thấy Accessories với ID #{id}.";
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra xem có sản phẩm nào đang sử dụng accessories này không
            var productCount = await _db.Products
                .AsNoTracking()
                .CountAsync(p => p.AccessoriesID == id && !p.IsDeleted, ct);

            ViewBag.ProductCount = productCount;
            return View(accessory);
        }

        // POST: Admin/Accessories/Delete/{id}
        [HttpPost("{id:long}/delete")]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(long id, CancellationToken ct = default)
        {
            var accessory = await _db.accessories.FindAsync(new object[] { id }, ct);
            if (accessory == null)
            {
                TempData["Error"] = $"Không tìm thấy Accessories với ID #{id}.";
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra xem có sản phẩm nào đang sử dụng accessories này không
            var productCount = await _db.Products
                .CountAsync(p => p.AccessoriesID == id && !p.IsDeleted, ct);

            if (productCount > 0)
            {
                TempData["Error"] = $"Không thể xóa Accessories này vì có {productCount} sản phẩm đang sử dụng.";
                return RedirectToAction(nameof(Details), new { id = id });
            }

            _db.accessories.Remove(accessory);
            await _db.SaveChangesAsync(ct);

            TempData["Success"] = $"Đã xóa Accessories \"{accessory.Name}\" thành công.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> AccessoriesExists(long id, CancellationToken ct = default)
        {
            return await _db.accessories.AnyAsync(a => a.AccessoriesID == id, ct);
        }
    }
}

