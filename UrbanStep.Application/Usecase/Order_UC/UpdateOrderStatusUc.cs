using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.State_interface;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class UpdateOrderStatusUc
    {
        private readonly IRepository<Order, int> _orderRepo;
        private readonly IReadOnlyCollection<IOrderState> _states;

        public UpdateOrderStatusUc(
            IRepository<Order, int> orderRepo,
            IEnumerable<IOrderState> states)
        {
            _orderRepo = orderRepo;
            _states = states.ToArray();
        }

        public async Task ExecuteAsync(
            UpdateOrderStatusRequest req,
            ActorRole actorRole,
            CancellationToken ct = default)
        {
            var order = await _orderRepo.GetByIdAsync(req.OrderID, ct);
            if (order is null)
                throw new KeyNotFoundException($"Order '{req.OrderID}' not found.");

            if (!order.Status)
                throw new InvalidOperationException("Order is inactive, cannot update.");

            var ctx = new OrderStateContext(order.OrderStatus, _states);

            var action = MapAction(req.NewStatus);

            var next = await ctx.TransitAsync(action, actorRole, order, ct);

            ctx.MoveTo(next);

            order.OrderStatus = next;

            if (!string.IsNullOrWhiteSpace(req.Note))
            {
                var stamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                order.OrderNote = string.IsNullOrWhiteSpace(order.OrderNote)
                    ? $"[{stamp}] Status -> {req.NewStatus}. Note: {req.Note}"
                    : $"{order.OrderNote}\n[{stamp}] Status -> {req.NewStatus}. Note: {req.Note}";
            }

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync(ct);
        }

        private static OrderAction MapAction(OrderStatus target)
            => target switch
            {
                OrderStatus.DangDongGoi => OrderAction.Confirm,
                OrderStatus.DangGiao => OrderAction.ToDelivering,
                OrderStatus.DaGiaoThanhCong => OrderAction.Complete,
                OrderStatus.DaHuy => OrderAction.Cancel,
                _ => throw new InvalidOperationException($"Khong ho tro chuyen toi trang thai {target}")
            };
    }
}
