using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;

namespace UrbanStep.Application.Usecase.Order_UC.CommandPattern
{
    public sealed class CancelOrderCommand : IOrderCommand
    {
        public CancelOrderCommand(int orderId, string reason, ActorRole actorRole)
        {
            OrderId = orderId;
            Reason = reason;
            ActorRole = actorRole;
        }

        public int OrderId { get; }
        public string Reason { get; }
        public ActorRole ActorRole { get; }

        public Task ExecuteAsync(IOrderCommandContext context, CancellationToken ct = default)
        {
            return context.CancelOrderUc.ExecuteAsync(
                new CancelOrderRequestDTO
                {
                    OrderID = OrderId,
                    Reason = Reason
                },
                ActorRole,
                ct);
        }
    }
}
