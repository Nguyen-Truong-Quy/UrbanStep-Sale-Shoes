using ComputerSales.Application.UseCase.Order_UC;
using ComputerSales.Application.UseCaseDTO.Order_DTO;
using ComputerSales.Application.UseCaseDTO.Order_DTO.CancelOrder;
using ComputerSales.Application.UseCaseDTO.Order_DTO.GetOrderByID;
using ComputerSales.Domain.Entity.E_Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ComputerSalesProject_MVC.Areas.Admin.Pages.Orders
{
    [Authorize(Roles = "admin")]
    public class DetailsModel : PageModel
    {
        private readonly GetOrderByID_UC _getOrder;
        private readonly CancelOrder_UC _cancelOrder;

        public DetailsModel(GetOrderByID_UC getOrder, CancelOrder_UC cancelOrder)
        {
            _getOrder = getOrder;
            _cancelOrder = cancelOrder;
        }

        public OrderOutputDTO Order { get; set; }

        [BindProperty]
        public int OrderId { get; set; }

        [BindProperty]
        public string? CancelReason { get; set; }

        public async Task<IActionResult> OnGetAsync(int id,CancellationToken ct)
        {
            Order = await _getOrder.HandleAsync(new InputGetOrderByID(id),ct);

            if (Order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng";
                return RedirectToPage("./Index");
            }

            OrderId = id;
            return Page();
        }

        public async Task<IActionResult> OnPostCancelAsync()
        {
            var result = await _cancelOrder.HandleAsync(new InputCancelOrder(OrderId, CancelReason));

            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

            return RedirectToPage(new { id = OrderId });
        }
    }
}
