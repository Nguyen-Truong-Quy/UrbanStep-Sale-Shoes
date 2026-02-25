using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.State_interface;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Order_UC.StateMachine.States
{
    public sealed class PackingState : IOrderState
    {
        public OrderStatus Status => OrderStatus.DangDongGoi;

        public Task<OrderStatus> HandleAsync(OrderAction action, ActorRole role, Order aggregate, CancellationToken ct)
        {
            if (action == OrderAction.ToDelivering && (role is ActorRole.Admin or ActorRole.Staff))
                return Task.FromResult(OrderStatus.DangGiao);

            throw new InvalidOperationException("Chi duoc chuyen sang Dang giao tu Dang dong goi.");
        }
    }
}
