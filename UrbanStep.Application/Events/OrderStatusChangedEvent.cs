using UrbanStep.Application.Abstractions.Events;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Events
{
    public sealed record OrderStatusChangedEvent(
        int OrderId,
        int CustomerId,
        OrderStatus OldStatus,
        OrderStatus NewStatus,
        DateTime ChangedAt) : IAppEvent;
}
