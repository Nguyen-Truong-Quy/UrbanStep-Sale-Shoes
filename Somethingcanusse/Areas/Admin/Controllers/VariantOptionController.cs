using ComputerSales.Application.UseCaseDTO.OptionalType_DTO;
using ComputerSales.Application.UseCaseDTO.OptionalValue_DTO;
using ComputerSales.Domain.Entity.EOptional;
using ComputerSales.Domain.Entity.EProduct;
using ComputerSales.Domain.Entity.EVariant;
using ComputerSales.Infrastructure.Persistence;
using ComputerSalesProject_MVC.Areas.Admin.Models.ProductVariantVM;
using ComputerSalesProject_MVC.Areas.Admin.Models.VariantOptionValue;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



[Authorize(Roles = "admin")]
[Area("Admin")]
[Route("Admin/[controller]/[action]")]
public class VariantOptionController : Controller
{
    private readonly AppDbContext _db;

    public VariantOptionController(AppDbContext db)
    {
        _db = db;
    }

    // ======================== OPTION TYPE LIST ======================== //
    [HttpGet]
    public async Task<IActionResult> Index(long variantId, CancellationToken ct)
    {
        var variant = await _db.productVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == variantId, ct);

        if (variant == null) return NotFound();

        // Lấy OptionType từ ProductOptionType dựa trên ProductId của Variant
        // Mỗi Product có OptionType riêng (thông qua ProductOptionType)
        // Tất cả ProductVariant của Product đó có thể sử dụng OptionType đó
        var optionTypes = await (from pot in _db.productOptionTypes
                                 join ot in _db.optionTypes on pot.OptionTypeId equals ot.Id
                                 where pot.ProductId == variant.ProductId
                                 select ot).ToListAsync(ct);

        ViewBag.VariantId = variantId;
        ViewBag.ProductId = variant.ProductId;

        return View(optionTypes);
    }

    // ======================== CREATE OPTION TYPE ======================== //
    [HttpGet]
    public IActionResult CreateOptionType(long productId, long variantId)
    {
        ViewBag.ProductId = productId;
        ViewBag.VariantId = variantId;
        return View(new OptionalTypeInput("", ""));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOptionType(OptionalTypeInput input, [FromForm] long productId, [FromForm] long variantId, CancellationToken ct)
    {
        // LUÔN set ViewBag trước tiên để view có thể sử dụng
        ViewBag.ProductId = productId;
        ViewBag.VariantId = variantId;

        // Validate productId và variantId
        if (productId <= 0 || variantId <= 0)
        {
            ModelState.AddModelError(string.Empty, "ProductId hoặc VariantId không hợp lệ.");
            return View(input ?? new OptionalTypeInput("", ""));
        }

        // Kiểm tra variant có tồn tại và thuộc product không
        var variant = await _db.productVariants
            .FirstOrDefaultAsync(v => v.Id == variantId && v.ProductId == productId, ct);
        if (variant == null)
        {
            ModelState.AddModelError(string.Empty, "Variant không tồn tại hoặc không thuộc Product này.");
            return View(input ?? new OptionalTypeInput("", ""));
        }

        // Validate input null
        if (input == null)
        {
            ModelState.AddModelError(string.Empty, "Dữ liệu không hợp lệ.");
            return View(new OptionalTypeInput("", ""));
        }

        // Bỏ qua validation cho Code vì Code được tạo tự động
        ModelState.Remove(nameof(input.Code));

        // Validate Name không được rỗng
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            ModelState.AddModelError(nameof(input.Name), "Tên OptionType không được để trống.");
        }

        // Nếu lỗi model, ViewBag đã được set ở trên
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            // Kiểm tra xem Product này đã có OptionType nào chưa (chỉ cho phép 1 OptionType mỗi Product)
            var existingProductOptionType = await _db.productOptionTypes
                .Where(pot => pot.ProductId == productId)
                .FirstOrDefaultAsync(ct);

            if (existingProductOptionType != null)
            {
                // Lấy tên OptionType hiện tại để hiển thị thông báo
                var existingOptionType = await _db.optionTypes
                    .Where(ot => ot.Id == existingProductOptionType.OptionTypeId)
                    .FirstOrDefaultAsync(ct);

                var existingName = existingOptionType?.Name ?? "không xác định";
                ModelState.AddModelError(string.Empty, 
                    $"Product này đã có OptionType '{existingName}'. Mỗi Product chỉ được phép có 1 OptionType duy nhất. " +
                    $"Vui lòng xóa OptionType hiện tại trước khi tạo mới.");
                return View(input);
            }

            // Kiểm tra xem Product này đã có OptionType với tên tương tự chưa (backup check)
            var name = input.Name == null ? null : input.Name.Trim();
            var existingOptionTypeByName = await (
                from pot in _db.productOptionTypes
                join ot in _db.optionTypes on pot.OptionTypeId equals ot.Id
                where pot.ProductId == productId
                      && (name == null ? ot.Name == null : ot.Name == name)
                select ot
            ).FirstOrDefaultAsync(ct);

            if (existingOptionTypeByName != null)
            {
                ModelState.AddModelError(nameof(input.Name), "OptionType với tên này đã tồn tại trong Product này.");
                return View(input);
            }

            var count = await _db.optionTypes.CountAsync(ct);
            var autoCode = $"OPT_{(count + 1).ToString("D2")}";

            // Tạo OptionType mới và gán cho Product thông qua ProductOptionType
            // Mỗi Product có OptionType riêng, không dùng chung với Product khác
            var newType = new OptionType { Code = autoCode, Name = input.Name?.Trim() ?? "" };
            _db.optionTypes.Add(newType);
            await _db.SaveChangesAsync(ct);

            // Gán OptionType cho Product
            _db.productOptionTypes.Add(new ProductOptionType
            {
                ProductId = productId,
                OptionTypeId = newType.Id
            });

            await _db.SaveChangesAsync(ct);

            TempData["Success"] = $"Thêm OptionType thành công! (Code = {autoCode})";

            // Trả về variantId để quay lại Index - phải chỉ rõ area
            return RedirectToAction(nameof(Index), new { area = "Admin", variantId = variantId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Lỗi khi tạo OptionType: {ex.Message}");
            return View(input);
        }
    }


    // ======================== OPTION VALUE INDEX ======================== //
    [HttpGet] // CHỈ GIỮ HttpGet, KHÔNG gắn route riêng để tránh chồng URL
    public async Task<IActionResult> IndexOptionValue(
        long optionTypeId,
        long? variantId,
        string? q,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0 || pageSize > 200) pageSize = 20;

        var type = await _db.optionTypes.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == optionTypeId, ct);
        if (type == null) return NotFound($"Không tìm thấy OptionType #{optionTypeId}");

        var query = _db.optionalValues.AsNoTracking()
            .Where(v => v.OptionTypeId == optionTypeId);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var key = q.Trim();
            query = query.Where(v => v.Value.Contains(key));
        }

        var total = await query.CountAsync(ct);

        HashSet<long> assignedIds = new();
        if (variantId.HasValue)
        {
            assignedIds = new HashSet<long>(
                await _db.variantOptionValues
                    .Where(v => v.VariantId == variantId.Value)
                    .Select(v => (long)v.OptionalValueId)
                    .ToListAsync(ct)
            );
        }


        var items = await query
            .OrderBy(v => v.SortOrder).ThenBy(v => v.Value)
            .Select(v => new OptionValueRowVM
            {
                Id = v.Id,
                OptionTypeId = v.OptionTypeId,
                Value = v.Value,
                SortOrder = v.SortOrder,
                Price = v.Price,
                IsAssigned = assignedIds.Contains(v.Id)
            })
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        var vm = new OptionValueIndexVM
        {
            OptionTypeId = type.Id,
            OptionTypeCode = type.Code,
            OptionTypeName = type.Name,
            VariantId = variantId,
            Items = items,
            Query = q,
            Page = page,
            PageSize = pageSize,
            TotalItems = total
        };

        return View(vm);
    }

    // ======================== CREATE OPTION VALUE ======================== //
    [HttpGet]
    public IActionResult CreateOptionValue(long optionTypeId, long variantId)
    {
        ViewBag.OptionTypeId = optionTypeId;
        ViewBag.VariantId = variantId;
        return View(new OptionalValueInput((int)optionTypeId, "", 0, 0));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOptionValue(OptionalValueInput input, long variantId, CancellationToken ct)
    {
        var valueNorm = (input.Value ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(valueNorm))
        {
            ModelState.AddModelError(nameof(input.Value), "Giá trị không được để trống.");
            ViewBag.OptionTypeId = input.OptionTypeId;
            ViewBag.VariantId = variantId;
            return View(input);
        }

        var exists = await _db.optionalValues
            .AnyAsync(x => x.OptionTypeId == input.OptionTypeId && x.Value == valueNorm, ct);

        if (exists)
        {
            ModelState.AddModelError(nameof(input.Value), "Giá trị này đã tồn tại trong OptionType hiện tại.");
            ViewBag.OptionTypeId = input.OptionTypeId;
            ViewBag.VariantId = variantId;
            return View(input);
        }

        try
        {
            _db.optionalValues.Add(new OptionalValue
            {
                OptionTypeId = input.OptionTypeId,
                Value = valueNorm,
                SortOrder = input.SortOrder,
                Price = input.Price
            });

            await _db.SaveChangesAsync(ct);
            TempData["Success"] = "Thêm OptionValue thành công!";
            return RedirectToAction(nameof(IndexOptionValue),
                new { optionTypeId = input.OptionTypeId, variantId });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(input.Value),
                "Giá trị đã tồn tại (cập nhật đồng thời). Vui lòng thử lại.");
            ViewBag.OptionTypeId = input.OptionTypeId;
            ViewBag.VariantId = variantId;
            return View(input);
        }
    }


    // ======================== EDIT/DELETE OPTION TYPE & VALUE ======================== //
    [HttpGet]
    public async Task<IActionResult> EditOptionType(long id, long variantId, CancellationToken ct)
    {
        var type = await _db.optionTypes.FindAsync(new object[] { id }, ct);
        if (type == null) return NotFound();

        ViewBag.VariantId = variantId;
        ViewBag.ProductId = await _db.productVariants
            .Where(v => v.Id == variantId)
            .Select(v => v.ProductId)
            .FirstOrDefaultAsync(ct);

        return View(new OptionalTypeInput(type.Code, type.Name));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditOptionType(long id, long variantId, OptionalTypeInput input, CancellationToken ct)
    {
        var type = await _db.optionTypes.FindAsync(new object[] { id }, ct);
        if (type == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.VariantId = variantId;
            ViewBag.ProductId = await _db.productVariants.Where(v => v.Id == variantId).Select(v => v.ProductId).FirstOrDefaultAsync(ct);
            return View(input);
        }

        try
        {
            type.Name = input.Name?.Trim() ?? type.Name;
            _db.Update(type);
            await _db.SaveChangesAsync(ct);

            TempData["Success"] = "Cập nhật OptionType thành công.";
            return RedirectToAction(nameof(Index), new { variantId });
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, $"Lỗi khi cập nhật: {ex.Message}");
            ViewBag.VariantId = variantId;
            ViewBag.ProductId = await _db.productVariants.Where(v => v.Id == variantId).Select(v => v.ProductId).FirstOrDefaultAsync(ct);
            return View(input);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOptionType(long id, long variantId, CancellationToken ct)
    {
        var type = await _db.optionTypes.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (type == null)
        {
            TempData["Error"] = "OptionType không tồn tại.";
            return RedirectToAction(nameof(Index), new { variantId });
        }

        // Lấy ProductId từ Variant
        var variant = await _db.productVariants
            .FirstOrDefaultAsync(v => v.Id == variantId, ct);
        if (variant == null)
        {
            TempData["Error"] = "Variant không tồn tại.";
            return RedirectToAction(nameof(Index), new { variantId });
        }

        using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            // Xóa VariantOptionValue của tất cả Variant thuộc Product này liên quan đến OptionType này
            var variantOptionValues = await (from vov in _db.variantOptionValues
                                             join v in _db.productVariants on vov.VariantId equals v.Id
                                             join ov in _db.optionalValues on vov.OptionalValueId equals ov.Id
                                             where v.ProductId == variant.ProductId && ov.OptionTypeId == id
                                             select vov).ToListAsync(ct);
            if (variantOptionValues.Count > 0) _db.variantOptionValues.RemoveRange(variantOptionValues);

            // Xóa OptionValue của OptionType này
            var values = await _db.optionalValues.Where(v => v.OptionTypeId == id).ToListAsync(ct);
            if (values.Count > 0) _db.optionalValues.RemoveRange(values);

            // Xóa ProductOptionType link của Product này
            var productLink = await _db.productOptionTypes
                .FirstOrDefaultAsync(pot => pot.ProductId == variant.ProductId && pot.OptionTypeId == id, ct);
            if (productLink != null) _db.productOptionTypes.Remove(productLink);

            // Xóa OptionType (vì mỗi OptionType chỉ thuộc về 1 Product)
            _db.optionTypes.Remove(type);

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            TempData["Success"] = "Đã xoá OptionType và toàn bộ OptionValue liên quan.";
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            TempData["Error"] = $"Không thể xoá: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { variantId });
    }

    [HttpGet]
    public async Task<IActionResult> EditOptionValue(long id, long variantId, CancellationToken ct)
    {
        var val = await _db.optionalValues.FindAsync(new object[] { id }, ct);
        if (val == null) return NotFound();

        ViewBag.VariantId = variantId;
        ViewBag.OptionTypeId = val.OptionTypeId;

        return View(new OptionalValueInput(val.OptionTypeId, val.Value, val.SortOrder, val.Price));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditOptionValue(long id, long variantId, OptionalValueInput input, CancellationToken ct)
    {
        var val = await _db.optionalValues.FindAsync(new object[] { id }, ct);
        if (val == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.VariantId = variantId;
            ViewBag.OptionTypeId = val.OptionTypeId;
            return View(input);
        }

        var valueNorm = (input.Value ?? string.Empty).Trim();
        var duplicate = await _db.optionalValues
            .AnyAsync(x => x.Id != id && x.OptionTypeId == val.OptionTypeId && x.Value == valueNorm, ct);
        if (duplicate)
        {
            ModelState.AddModelError(nameof(input.Value), "Giá trị đã tồn tại trong OptionType này.");
            ViewBag.VariantId = variantId;
            ViewBag.OptionTypeId = val.OptionTypeId;
            return View(input);
        }

        try
        {
            val.Value = valueNorm;
            val.SortOrder = input.SortOrder;
            val.Price = input.Price;

            _db.Update(val);
            await _db.SaveChangesAsync(ct);

            TempData["Success"] = "Cập nhật OptionValue thành công.";
            return RedirectToAction(nameof(IndexOptionValue), new { optionTypeId = val.OptionTypeId, variantId });
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(string.Empty, $"Lỗi khi cập nhật: {ex.Message}");
            ViewBag.VariantId = variantId;
            ViewBag.OptionTypeId = val.OptionTypeId;
            return View(input);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOptionValue(long id, long variantId, CancellationToken ct)
    {
        var val = await _db.optionalValues.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (val == null) return NotFound();

        try
        {
            _db.optionalValues.Remove(new OptionalValue { Id = (int)id });
            await _db.SaveChangesAsync(ct);

            TempData["Success"] = "Đã xoá OptionValue.";
        }
        catch (DbUpdateException ex)
        {
            TempData["Error"] = $"Không thể xoá OptionValue: {ex.Message}";
        }

        return RedirectToAction(nameof(IndexOptionValue), new { optionTypeId = val.OptionTypeId, variantId });
    }

    // ======================== ASSIGN/UNASSIGN SINGLE ======================== //
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignValue(long optionValueId, long variantId, bool assign, long optionTypeId, CancellationToken ct)
    {
        if (optionTypeId == 0) // fallback
            optionTypeId = await _db.optionalValues.Where(x => x.Id == optionValueId)
                              .Select(x => (long)x.OptionTypeId).FirstOrDefaultAsync(ct);

        using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var exists = await _db.variantOptionValues
                .AnyAsync(v => v.VariantId == variantId && v.OptionalValueId == optionValueId, ct);

            if (assign)
            {
                if (!exists)
                {
                    _db.variantOptionValues.Add(new VariantOptionValue { VariantId = (int)variantId, OptionalValueId = (int)optionValueId });
                    TempData["Success"] = "Đã assign OptionValue thành công.";
                }
                else
                {
                    TempData["Info"] = "OptionValue đã được assign rồi.";
                }
            }
            else if (exists)
            {
                var rec = await _db.variantOptionValues
                    .FirstAsync(v => v.VariantId == variantId && v.OptionalValueId == optionValueId, ct);
                _db.variantOptionValues.Remove(rec);
                TempData["Success"] = "Đã unassign OptionValue thành công.";
            }
            else
            {
                TempData["Info"] = "OptionValue chưa được assign.";
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return RedirectToAction(nameof(IndexOptionValue), new { optionTypeId, variantId });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            TempData["Error"] = $"Lỗi khi cập nhật assign: {ex.Message}";
            return RedirectToAction(nameof(IndexOptionValue), new { optionTypeId, variantId });
        }
    }

    // ======================== ASSIGN MULTI (CHECKBOX) ======================== //
    [HttpGet]
    public async Task<IActionResult> AssignToVariant(long variantId, long optionTypeId, CancellationToken ct)
    {
        var variant = await _db.productVariants.FirstOrDefaultAsync(v => v.Id == variantId, ct);
        if (variant == null) return NotFound("Variant không tồn tại.");

        var allValues = await _db.optionalValues.AsNoTracking()
            .Where(ov => ov.OptionTypeId == optionTypeId)
            .OrderBy(ov => ov.SortOrder)
            .Select(ov => new { ov.Id, ov.Value, ov.Price, ov.SortOrder })
            .ToListAsync(ct);

        var assignedIds = await _db.variantOptionValues
            .Where(vov => vov.VariantId == variantId && vov.OptionalValue.OptionTypeId == optionTypeId)
            .Select(vov => vov.OptionalValueId)
            .ToListAsync(ct);

        var vm = new AssignToVariantVM
        {
            VariantId = variantId,
            OptionTypeId = optionTypeId,
            Items = allValues.Select(av => new AssignItemVM
            {
                Id = av.Id,
                Value = av.Value,
                Price = av.Price,
                SortOrder = av.SortOrder,
                IsAssigned = assignedIds.Contains(av.Id)
            }).ToList()
        };

        ViewBag.VariantId = variantId;
        ViewBag.OptionTypeName = await _db.optionTypes.Where(ot => ot.Id == optionTypeId)
            .Select(ot => ot.Name).FirstOrDefaultAsync(ct);

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignToVariant(long variantId, long optionTypeId, List<long> selectedIds, CancellationToken ct)
    {
        using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var oldAssigns = await _db.variantOptionValues
                .Where(vov => vov.VariantId == variantId && vov.OptionalValue.OptionTypeId == optionTypeId)
                .ToListAsync(ct);
            _db.variantOptionValues.RemoveRange(oldAssigns);

            foreach (var valueId in selectedIds)
                _db.variantOptionValues.Add(new VariantOptionValue { VariantId = (int)variantId, OptionalValueId = (int)valueId });

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            TempData["Success"] = $"Đã cập nhật assign ({selectedIds.Count} values).";
            return RedirectToAction(nameof(IndexOptionValue),
                "VariantOption",
                new { area = "Admin", optionTypeId, variantId });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(AssignToVariant), new { variantId, optionTypeId });
        }
    }
}
