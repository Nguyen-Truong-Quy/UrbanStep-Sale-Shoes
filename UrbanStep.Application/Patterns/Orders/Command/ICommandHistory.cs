namespace UrbanStep.Application.Patterns.Orders.Command
{
    public interface ICommandHistory
    {
        void Push(string historyKey, IOrderCommand command);
        bool TryPop(string historyKey, out IOrderCommand? command);
    }
}


