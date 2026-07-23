using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Order_UC;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.E_Order;
using Xunit;

namespace UrbanStep.Application.Tests;

public sealed class PublicOrderTrackingTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldReturnOrderDetails_WhenPhoneMatchesCustomer()
    {
        var customer = Customer.create(null, "A", null, "HCM", "0909123456", new DateTime(2000, 1, 1), 1);
        customer.CustomerID = 12;

        var order = Order.Create(
            orderTime: new DateTime(2026, 7, 22, 10, 0, 0),
            customerID: customer.CustomerID,
            paymentID: null,
            orderStatus: OrderStatus.DangGiao,
            orderNote: "tracking",
            subtotal: 100_000m,
            discountTotal: 0m,
            shippingFee: 10_000m);
        order.OrderID = 2001;

        var uc = new TrackPublicOrderUc(
            new InMemoryOrderRepository(new[] { order }),
            new InMemoryCustomerRepository(new[] { customer }));

        var result = await uc.ExecuteAsync(2001, "0909 123 456");

        Assert.Equal(2001, result.OrderID);
        Assert.Equal(OrderStatus.DangGiao, result.OrderStatus);
        Assert.Equal(110_000m, result.GrandTotal);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldThrow_WhenPhoneDoesNotMatch()
    {
        var customer = Customer.create(null, "A", null, "HCM", "0909123456", new DateTime(2000, 1, 1), 1);
        customer.CustomerID = 12;

        var order = Order.Create(
            orderTime: new DateTime(2026, 7, 22, 10, 0, 0),
            customerID: customer.CustomerID,
            paymentID: null,
            orderStatus: OrderStatus.ChoXacNhan,
            orderNote: "tracking",
            subtotal: 100_000m,
            discountTotal: 0m,
            shippingFee: 10_000m);
        order.OrderID = 2002;

        var uc = new TrackPublicOrderUc(
            new InMemoryOrderRepository(new[] { order }),
            new InMemoryCustomerRepository(new[] { customer }));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => uc.ExecuteAsync(2002, "0999999999"));
    }

    private sealed class InMemoryOrderRepository : IRepository<Order, int>
    {
        private readonly List<Order> _orders;

        public InMemoryOrderRepository(IEnumerable<Order> orders) => _orders = orders.ToList();

        public IQueryable<Order> Query(bool asNoTracking = true) => _orders.AsQueryable();
        public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default) => Task.FromResult(_orders.FirstOrDefault(x => x.OrderID == id));
        public Task AddAsync(Order entity, CancellationToken ct = default) => throw new NotSupportedException();
        public Task AddRangeAsync(IEnumerable<Order> entities, CancellationToken ct = default) => throw new NotSupportedException();
        public void Update(Order entity) => throw new NotSupportedException();
        public void Remove(Order entity) => throw new NotSupportedException();
        public Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<Order, bool>> predicate, CancellationToken ct = default) => Task.FromResult(_orders.AsQueryable().Any(predicate));
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public void RemoveRange(IEnumerable<Order> entities) => throw new NotSupportedException();
    }

    private sealed class InMemoryCustomerRepository : IRepository<Customer, int>
    {
        private readonly List<Customer> _customers;

        public InMemoryCustomerRepository(IEnumerable<Customer> customers) => _customers = customers.ToList();

        public IQueryable<Customer> Query(bool asNoTracking = true) => _customers.AsQueryable();
        public Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default) => Task.FromResult(_customers.FirstOrDefault(x => x.CustomerID == id));
        public Task AddAsync(Customer entity, CancellationToken ct = default) => throw new NotSupportedException();
        public Task AddRangeAsync(IEnumerable<Customer> entities, CancellationToken ct = default) => throw new NotSupportedException();
        public void Update(Customer entity) => throw new NotSupportedException();
        public void Remove(Customer entity) => throw new NotSupportedException();
        public Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<Customer, bool>> predicate, CancellationToken ct = default) => Task.FromResult(_customers.AsQueryable().Any(predicate));
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public void RemoveRange(IEnumerable<Customer> entities) => throw new NotSupportedException();
    }

}
