using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.StatisticsDTO;
using UrbanStep.Application.Usecase.Statistics_UC;
using UrbanStep.Domain.Entity.E_Order;

using Xunit;

namespace UrbanStep.Application.Tests;

public sealed class RevenueStatisticsTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldIncludeOrdersInsideEachDaySeries()
    {
        var day = new DateTime(2026, 7, 20, 10, 15, 0);
        var deliveredOrder = Order.Create(
            orderTime: day,
            customerID: 12,
            paymentID: null,
            orderStatus: OrderStatus.DaGiaoThanhCong,
            orderNote: "done",
            subtotal: 500_000m,
            discountTotal: 0m,
            shippingFee: 20_000m);
        deliveredOrder.OrderID = 101;
        deliveredOrder.PaymentStatus = PaymentStatus.DaThanhToan;

        var failedOrder = Order.Create(
            orderTime: day.AddHours(2),
            customerID: 20,
            paymentID: null,
            orderStatus: OrderStatus.GiaoThatBai,
            orderNote: "failed",
            subtotal: 900_000m,
            discountTotal: 0m,
            shippingFee: 30_000m);
        failedOrder.OrderID = 999;

        var repo = new InMemoryOrderRepository(new[] { deliveredOrder, failedOrder });
        var logger = new FakeLogger<GetRevenueStatisticsUc>();
        var uc = new GetRevenueStatisticsUc(repo, logger);

        var result = await uc.ExecuteAsync(new RevenueStatisticsQueryDTO
        {
            From = day.Date,
            To = day.Date
        });

        var point = Assert.Single(result.Series);
        Assert.Equal(520_000m, point.Revenue);
        Assert.Equal(1, point.OrderCount);
        var order = Assert.Single(point.Orders);
        Assert.Equal(101, order.OrderId);
        Assert.Equal(12, order.CustomerId);
        Assert.Equal(PaymentStatus.DaThanhToan, order.PaymentStatus);
        Assert.Equal(OrderStatus.DaGiaoThanhCong, order.OrderStatus);
        Assert.Equal(520_000m, order.GrandTotal);
    }

    private sealed class InMemoryOrderRepository : IRepository<Order, int>
    {
        private readonly List<Order> _orders;

        public InMemoryOrderRepository(IEnumerable<Order> orders)
        {
            _orders = orders.ToList();
        }

        public IQueryable<Order> Query(bool asNoTracking = true) => _orders.AsQueryable();

        public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_orders.FirstOrDefault(x => x.OrderID == id));

        public Task AddAsync(Order entity, CancellationToken ct = default) => throw new NotSupportedException();
        public Task AddRangeAsync(IEnumerable<Order> entities, CancellationToken ct = default) => throw new NotSupportedException();
        public void Update(Order entity) => throw new NotSupportedException();
        public void Remove(Order entity) => throw new NotSupportedException();
        public Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<Order, bool>> predicate, CancellationToken ct = default)
            => Task.FromResult(_orders.AsQueryable().Any(predicate));
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public void RemoveRange(IEnumerable<Order> entities) => throw new NotSupportedException();
    }

    private sealed class FakeLogger<T> : IAppLogger<T>
    {
        private sealed class NullScope : IDisposable
        {
            public void Dispose() { }
        }

        public IDisposable BeginScope(IDictionary<string, object?> scopeData) => new NullScope();
        public void LogError(Exception ex, string messageTemplate, params object?[] args) { }
        public void LogInformation(string messageTemplate, params object?[] args) { }
        public void LogWarning(Exception? ex, string messageTemplate, params object?[] args) { }
    }
}
