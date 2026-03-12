using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC.CommandPattern
{
    public sealed class OrderCommandContext : IOrderCommandContext
    {
        public OrderCommandContext(IRepository<Order, int> orderRepository)
        {
            OrderRepository = orderRepository;
        }

        public IRepository<Order, int> OrderRepository { get; }
    }
}
