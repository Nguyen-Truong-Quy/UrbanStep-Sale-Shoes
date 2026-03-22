using Moq;
using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Statistics_UC;
using UrbanStep.Application.UseCaseDTO.StatisticsDTO;
using UrbanStep.Domain.Entity.E_Order;
using Xunit;

namespace UrbanStep.Application.Tests
{
    public class RevenueStatisticsUseCaseTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldOnlyIncludeDeliveredAndActiveOrders()
        {
            var today = DateTime.Today;
            var orders = new List<Order>
            {
                CreateOrder(today.AddDays(-1), 100_000m, true, OrderStatus.DaGiaoThanhCong),
                CreateOrder(today.AddDays(-1), 200_000m, true, OrderStatus.DaGiaoThanhCong),
                CreateOrder(today.AddDays(-1), 500_000m, false, OrderStatus.DaGiaoThanhCong),
                CreateOrder(today.AddDays(-1), 700_000m, true, OrderStatus.DangGiao),
            };

            var uc = BuildUseCase(orders);

            var result = await uc.ExecuteAsync(new RevenueStatisticsQueryDTO
            {
                From = today.AddDays(-1),
                To = today.AddDays(-1)
            });

            Assert.Equal(300_000m, result.Summary.TotalRevenue);
            Assert.Equal(2, result.Summary.TotalOrders);
            Assert.Equal(150_000m, result.Summary.AverageOrderValue);
            Assert.Single(result.Series);
            Assert.Equal(300_000m, result.Series[0].Revenue);
            Assert.Equal(2, result.Series[0].OrderCount);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldSwapRange_WhenFromIsGreaterThanTo()
        {
            var today = DateTime.Today;
            var orders = new List<Order>
            {
                CreateOrder(today.AddDays(-2), 120_000m, true, OrderStatus.DaGiaoThanhCong),
                CreateOrder(today.AddDays(-1), 130_000m, true, OrderStatus.DaGiaoThanhCong)
            };

            var uc = BuildUseCase(orders);

            var result = await uc.ExecuteAsync(new RevenueStatisticsQueryDTO
            {
                From = today,
                To = today.AddDays(-2)
            });

            Assert.Equal(today.AddDays(-2), result.Range.From);
            Assert.Equal(today, result.Range.To);
            Assert.Equal(250_000m, result.Summary.TotalRevenue);
            Assert.Equal(2, result.Summary.TotalOrders);
            Assert.Equal(3, result.Series.Count);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldUseDefaultLast7Days_WhenRangeIsMissing()
        {
            var uc = BuildUseCase(new List<Order>());

            var result = await uc.ExecuteAsync(new RevenueStatisticsQueryDTO());

            Assert.Equal(DateTime.Today.AddDays(-6), result.Range.From);
            Assert.Equal(DateTime.Today, result.Range.To);
            Assert.Equal(7, result.Series.Count);
            Assert.Equal(0m, result.Summary.TotalRevenue);
            Assert.Equal(0, result.Summary.TotalOrders);
        }

        private static GetRevenueStatisticsUc BuildUseCase(List<Order> orders)
        {
            var repo = new FakeOrderRepository(orders);
            var logger = new Mock<IAppLogger<GetRevenueStatisticsUc>>();
            logger.Setup(x => x.BeginScope(It.IsAny<IDictionary<string, object?>>())).Returns(Mock.Of<IDisposable>());

            return new GetRevenueStatisticsUc(repo, logger.Object);
        }

        private static Order CreateOrder(DateTime day, decimal grandTotal, bool status, OrderStatus orderStatus)
        {
            var order = Order.Create(
                orderTime: day,
                customerID: 1,
                paymentID: null,
                orderStatus: orderStatus,
                OrderNote: null,
                subtotal: grandTotal,
                discountTotal: 0,
                shippingFee: 0);

            order.Status = status;
            return order;
        }

        private sealed class FakeOrderRepository : IRepository<Order, int>
        {
            private readonly List<Order> _orders;

            public FakeOrderRepository(List<Order> orders)
            {
                _orders = orders;
            }

            public IQueryable<Order> Query(bool asNoTracking = true) => _orders.AsQueryable();
            public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default) => Task.FromResult<Order?>(null);
            public Task AddAsync(Order entity, CancellationToken ct = default) => throw new NotImplementedException();
            public Task AddRangeAsync(IEnumerable<Order> entities, CancellationToken ct = default) => throw new NotImplementedException();
            public void Update(Order entity) => throw new NotImplementedException();
            public void Remove(Order entity) => throw new NotImplementedException();
            public Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<Order, bool>> predicate, CancellationToken ct = default) => throw new NotImplementedException();
            public Task<int> SaveChangesAsync(CancellationToken ct = default) => throw new NotImplementedException();
            public void RemoveRange(IEnumerable<Order> entities) => throw new NotImplementedException();
        }
    }
}
