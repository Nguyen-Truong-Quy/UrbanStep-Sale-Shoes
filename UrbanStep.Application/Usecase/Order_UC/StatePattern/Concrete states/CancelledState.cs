using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.State_interface;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Order_UC.StateMachine.States
{
    public sealed class CancelledState : IOrderState
    {
        public OrderStatus Status => OrderStatus.DaHuy;

        public Task<OrderStatus> HandleAsync(OrderAction action, ActorRole role, Order order, CancellationToken ct = default)
            => throw new InvalidOperationException("Don da huy, khong duoc doi trang thai.");
    }
}
