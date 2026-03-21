using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Patterns.Orders.Command
{
    public interface IOrderCommandContext
    {
        IRepository<Order, int> OrderRepository { get; }
    }
}


