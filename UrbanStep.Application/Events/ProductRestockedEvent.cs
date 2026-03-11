using UrbanStep.Application.Abstractions.Events;

namespace UrbanStep.Application.Events
{
    public sealed record ProductRestockedEvent(
        long ProductId,
        int VariantId,
        int OldQty,
        int NewQty,
        DateTime ChangedAt) : IAppEvent;
}
