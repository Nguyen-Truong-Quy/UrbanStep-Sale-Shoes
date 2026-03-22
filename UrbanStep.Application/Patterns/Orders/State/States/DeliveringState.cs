using UrbanStep.Application.Patterns.Orders.State.Context;
using UrbanStep.Application.Patterns.Orders.State.Abstractions;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Patterns.Orders.State.States
{
    public sealed class DeliveringState : IOrderState
    {
        public OrderStatus Status => OrderStatus.DangGiao;

        public Task<OrderStatus> HandleAsync(OrderAction action, ActorRole role, Order order, CancellationToken ct)
        {
            if (action == OrderAction.Complete && (role is ActorRole.Shipper or ActorRole.Admin or ActorRole.Staff))
                return Task.FromResult(OrderStatus.DaGiaoThanhCong);

            throw new UnauthorizedAccessException("Chi shipper, admin hoac staff duoc hoan tat giao hang.");
        }
    }
}


