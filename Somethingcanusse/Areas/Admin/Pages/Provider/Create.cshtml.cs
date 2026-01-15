using ComputerSales.Application.UseCase.Provider_UC;
using ComputerSales.Application.UseCaseDTO.Provider_DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ComputerSalesProject_MVC.Areas.Admin.Pages.Provider
{
    [Authorize(Roles = "admin")]
    public class CreateModel : PageModel
    {
        private readonly CreateProvider_UC _create;

        [BindProperty]
        public ProviderInput Input { get; set; } = new ProviderInput(string.Empty);

        public CreateModel(CreateProvider_UC create)
        {
            _create = create;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var created = await _create.HandleAsync(Input, ct);
            if (created == null)
            {
                TempData["ErrorMessage"] = "Tạo nhà cung cấp thất bại";
                return Page();
            }

            TempData["SuccessMessage"] = "Tạo thành công";
            return Redirect("/Admin/Provider/Index");
        }
    }
}

