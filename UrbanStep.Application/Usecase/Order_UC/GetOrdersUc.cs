using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Common.Pages;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.OrderDTO.GetAllOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class GetOrdersUc
    {
        private readonly IRepository<Order, int> _orderRepo;

        public GetOrdersUc(IRepository<Order, int> orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<PagedResult<OrderListItemDto>> ExecuteAsync(GetOrdersQuery q, CancellationToken ct = default)
        {
            var page = q.Page <= 0 ? 1 : q.Page;
            var pageSize = q.PageSize <= 0 ? 20 : Math.Min(q.PageSize, 200);

            var query = _orderRepo.Query(asNoTracking: true);

            if (q.Status.HasValue)
                query = query.Where(x => x.Status == q.Status.Value);

            if (q.OrderStatus.HasValue)
                query = query.Where(x => x.OrderStatus == q.OrderStatus.Value);

            if (q.CustomerId.HasValue)
                query = query.Where(x => x.IDCustomer == q.CustomerId.Value);

            if (q.From.HasValue)
                query = query.Where(x => x.OrderTime >= q.From.Value);

            if (q.To.HasValue)
                query = query.Where(x => x.OrderTime <= q.To.Value);

            // total
            var total = await query.CountAsync(ct);

            // paging + sort mới nhất trước
            var items = await query
                .OrderByDescending(x => x.OrderTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new OrderListItemDto
                {
                    OrderID = x.OrderID,
                    OrderTime = x.OrderTime,
                    IDCustomer = x.IDCustomer,
                    PaymentID = x.PaymentID,
                    OrderStatus = x.OrderStatus,
                    Subtotal = x.Subtotal,
                    DiscountTotal = x.DiscountTotal,
                    ShippingFee = x.ShippingFee,
                    GrandTotal = x.GrandTotal,
                    Status = x.Status
                })
                .ToListAsync(ct);

            return new PagedResult<OrderListItemDto>
            {
                Page = page,
                PageSize = pageSize,
                Total = total,
                Items = items
            };
        }
    }
}
