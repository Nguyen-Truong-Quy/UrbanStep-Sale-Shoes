using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class CancelOrderUC
    {
        private readonly IRepository<Order, int> _orderRepo;

        public CancelOrderUC(IRepository<Order, int> orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task ExecuteAsync(CancelOrderRequest req, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Reason))
                throw new ArgumentException("Cancel reason is required.", nameof(req.Reason));

            var order = await _orderRepo.GetByIdAsync(req.OrderID, ct);
            if (order is null)
                throw new KeyNotFoundException($"Order '{req.OrderID}' not found.");

            if (!order.Status)
                throw new InvalidOperationException("Order is inactive, cannot cancel.");

            if (order.OrderStatus == OrderStatus.DaHuy) return;

            if (order.OrderStatus == OrderStatus.DaGiaoThanhCong)
                throw new InvalidOperationException("Cannot cancel an order that was delivered successfully.");

            // Nếu bạn muốn CHẶN huỷ khi đang giao hàng, bật dòng này:
            // if (order.OrderStatus == OrderStatus.DangGiao)
            //     throw new InvalidOperationException("Cannot cancel an order that is being delivered.");

            order.OrderStatus = OrderStatus.DaHuy;

            var stamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            var cancelNote = $"[{stamp}] CANCEL. Reason: {req.Reason}";
            order.OrderNote = string.IsNullOrWhiteSpace(order.OrderNote)
                ? cancelNote
                : $"{order.OrderNote}\n{cancelNote}";

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync(ct);
        }
    }
}
