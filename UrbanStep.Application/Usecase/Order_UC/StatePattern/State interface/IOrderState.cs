using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC.StatePattern.State_interface
{
    public interface IOrderState
    {
        OrderStatus Status { get; }
        Task<OrderStatus> HandleAsync(
            OrderAction action,
            ActorRole actorRole,
            Order aggregate,
            CancellationToken ct);
    }
}
