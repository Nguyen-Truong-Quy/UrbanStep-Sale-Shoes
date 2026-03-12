using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC.CommandPattern
{
    public interface IOrderCommandContext
    {
        IRepository<Order, int> OrderRepository { get; }
    }
}
