namespace UrbanStep.Application.Usecase.Order_UC.CommandPattern
{
    public interface ICommandHistory
    {
        void Push(string historyKey, IUndoableOrderCommand command);
        bool TryPop(string historyKey, out IUndoableOrderCommand? command);
    }
}
