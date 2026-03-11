namespace UrbanStep.Application.Abstractions.Events
{
    public interface IAppEventDispatcher
    {
        Task PublishAsync<TEvent>(TEvent appEvent, CancellationToken ct = default)
            where TEvent : IAppEvent;
    }
}
