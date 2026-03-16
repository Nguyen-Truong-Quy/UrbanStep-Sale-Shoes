namespace UrbanStep.Application.Usecase.Order_UC.CommandPattern
{
    public interface ICommandHistory
    {
        void Push(string historyKey, IOrderCommand command);
        bool TryPop(string historyKey, out IOrderCommand? command);
    }
}
