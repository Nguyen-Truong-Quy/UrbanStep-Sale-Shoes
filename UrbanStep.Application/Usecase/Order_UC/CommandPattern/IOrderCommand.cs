namespace UrbanStep.Application.Usecase.Order_UC.CommandPattern
{
    public interface IOrderCommand
    {
        int OrderId { get; }
        Task ExecuteAsync(IOrderCommandContext context, CancellationToken ct = default);
    }

    public interface IUndoableOrderCommand : IOrderCommand
    {
        Task UndoAsync(IOrderCommandContext context, CancellationToken ct = default);
    }
}
