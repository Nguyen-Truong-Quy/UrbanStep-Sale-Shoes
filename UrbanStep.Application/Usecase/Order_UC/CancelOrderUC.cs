using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.State_interface;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class CancelOrderUC
    {
        private readonly IRepository<Order, int> _orderRepo;
        private readonly IReadOnlyCollection<IOrderState> _states;

        public CancelOrderUC(
            IRepository<Order, int> orderRepo,
            IEnumerable<IOrderState> states)
        {
            _orderRepo = orderRepo;
            _states = states.ToArray();
        }

        public async Task ExecuteAsync(
            CancelOrderRequest req,
            ActorRole actorRole,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Reason))
                throw new ArgumentException("Cancel reason is required.", nameof(req.Reason));

            var order = await _orderRepo.GetByIdAsync(req.OrderID, ct);
            if (order is null)
                throw new KeyNotFoundException($"Order '{req.OrderID}' not found.");

            if (!order.Status)
                throw new InvalidOperationException("Order is inactive, cannot cancel.");

            var ctx = new OrderStateContext(order.OrderStatus, _states);
            var next = await ctx.TransitAsync(OrderAction.Cancel, actorRole, order, ct);

            ctx.MoveTo(next);
            order.OrderStatus = next;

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
