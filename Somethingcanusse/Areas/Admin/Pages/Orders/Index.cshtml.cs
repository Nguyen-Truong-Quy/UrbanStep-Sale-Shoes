using ComputerSales.Application.UseCase.Order_UC;
using ComputerSales.Application.UseCaseDTO.Order_DTO.GetOrdersList;
using ComputerSales.Domain.Entity.E_Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ComputerSalesProject_MVC.Areas.Admin.Pages.Orders
{
    [Authorize(Roles = "admin")]
    public class IndexModel : PageModel
    {
        private readonly GetOrdersList_UC getOrdersListUC;

        public IndexModel(GetOrdersList_UC getOrdersListUC)
        {
            this.getOrdersListUC = getOrdersListUC;
        }

        public GetOrdersListResultDTO Orders { get; set; }

        [BindProperty(SupportsGet = true)]
        public OrderStatus? Status { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Page { get; set; } = 1;

        public async Task OnGet(CancellationToken ct)
        {
            var input = new InputGetOrdersList(Status, Page, 10);
            Orders = await getOrdersListUC.HandleAsync(input, ct);
        }
    }
}
