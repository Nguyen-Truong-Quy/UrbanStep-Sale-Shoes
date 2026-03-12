using System.Collections.Concurrent;
using UrbanStep.Application.Usecase.Order_UC.CommandPattern;

namespace UrbanStep.Infrastructure.OrderCommandHistory
{
    public sealed class InMemoryCommandHistory : ICommandHistory
    {
        private readonly ConcurrentDictionary<string, ConcurrentStack<IOrderCommand>> _history = new();

        public void Push(string historyKey, IOrderCommand command)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(historyKey);
            ArgumentNullException.ThrowIfNull(command);

            var stack = _history.GetOrAdd(historyKey, _ => new ConcurrentStack<IOrderCommand>());
            stack.Push(command);
        }

        public bool TryPop(string historyKey, out IOrderCommand? command)
        {
            command = null;

            if (string.IsNullOrWhiteSpace(historyKey))
            {
                return false;
            }

            if (!_history.TryGetValue(historyKey, out var stack))
            {
                return false;
            }

            var popped = stack.TryPop(out var value);
            command = value;

            if (stack.IsEmpty)
            {
                _history.TryRemove(historyKey, out _);
            }

            return popped;
        }
    }
}
