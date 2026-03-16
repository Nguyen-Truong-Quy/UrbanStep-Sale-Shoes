namespace UrbanStep.Application.Abstractions.Events
{
    public interface IAppEventHandler<in TEvent> where TEvent : IAppEvent
    {
        Task HandleAsync(TEvent appEvent, CancellationToken ct = default);
    }
}
