using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Common.User;
using UrbanStep.Application.Usecase.Order_UC.CommandPattern;
using UrbanStep.Domain.Entity.E_Order;
using UrbanStep.Infrastructure.OrderCommandHistory;
using UrbanStep.Infrastructure.Persistence;
using UrbanStep.Infrastructure.Repositories;
using Xunit;

namespace UrbanStep.Application.Tests
{
    public sealed class OrderCommandInvokerTests
    {
        [Fact]
        public async Task Execute_AddOrderItemCommand_ShouldAddItem()
        {
            await using var db = CreateDbContext();
            var orderId = await SeedOrderAsync(db);
            var invoker = CreateInvoker(db);

            var command = CreateAddCommand(orderId, productVariantId: 1001, quantity: 2);

            await invoker.ExecuteAsync(orderId, command);

            var order = await db.Orders.Include(o => o.Details).FirstAsync(o => o.OrderID == orderId);
            Assert.Single(order.Details);
            Assert.Equal(2, order.Details.First().Quantity);
        }

        [Fact]
        public async Task Undo_AfterAdd_ShouldRollbackItem()
        {
            await using var db = CreateDbContext();
            var orderId = await SeedOrderAsync(db);
            var invoker = CreateInvoker(db);

            var command = CreateAddCommand(orderId, productVariantId: 1002, quantity: 1);
            await invoker.ExecuteAsync(orderId, command);

            await invoker.UndoAsync(orderId);

            var order = await db.Orders.Include(o => o.Details).FirstAsync(o => o.OrderID == orderId);
            Assert.Empty(order.Details);
        }

        [Fact]
        public async Task Undo_WhenHistoryEmpty_ShouldThrowInvalidOperationException()
        {
            await using var db = CreateDbContext();
            var orderId = await SeedOrderAsync(db);
            var invoker = CreateInvoker(db);

            await Assert.ThrowsAsync<InvalidOperationException>(() => invoker.UndoAsync(orderId));
        }

        [Fact]
        public async Task Undo_ShouldFollowLifo_ForMultipleCommands()
        {
            await using var db = CreateDbContext();
            var orderId = await SeedOrderAsync(db);
            var invoker = CreateInvoker(db);

            var first = CreateAddCommand(orderId, productVariantId: 2001, quantity: 1);
            var second = CreateAddCommand(orderId, productVariantId: 2001, quantity: 2);

            await invoker.ExecuteAsync(orderId, first);
            await invoker.ExecuteAsync(orderId, second);
            await invoker.UndoAsync(orderId);

            var order = await db.Orders.Include(o => o.Details).FirstAsync(o => o.OrderID == orderId);
            var item = Assert.Single(order.Details);
            Assert.Equal(1, item.Quantity);
        }

        [Fact]
        public async Task Execute_WhenQuantityInvalid_ShouldThrow()
        {
            await using var db = CreateDbContext();
            var orderId = await SeedOrderAsync(db);
            var invoker = CreateInvoker(db);

            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => CreateAddCommand(orderId, productVariantId: 3001, quantity: 0));

            Assert.Equal("quantity", ex.ParamName);
        }

        private static AddOrderItemCommand CreateAddCommand(int orderId, int productVariantId, int quantity)
            => new(
                orderId: orderId,
                productId: 1,
                productVariantId: productVariantId,
                quantity: quantity,
                unitPrice: 120m,
                discount: 10m,
                sku: "SKU-TEST",
                name: "Test Shoe",
                optionSummary: "Size 42",
                imageUrl: "test-image.jpg");

        private static async Task<int> SeedOrderAsync(AppDbContext db)
        {
            var order = Order.Create(
                orderTime: DateTime.UtcNow,
                customerID: 1,
                paymentID: null,
                orderStatus: OrderStatus.ChoXacNhan,
                OrderNote: null,
                subtotal: 0m,
                discountTotal: 0m,
                shippingFee: 0m);

            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();
            return order.OrderID;
        }

        private static OrderCommandInvoker CreateInvoker(AppDbContext db)
        {
            var orderRepo = new Repository<Order, int>(db);
            var context = new OrderCommandContext(orderRepo);
            var history = new InMemoryCommandHistory();
            var currentUser = new StubCurrentUser(99);
            return new OrderCommandInvoker(history, currentUser, context);
        }

        private static AppDbContext CreateDbContext()
        {
            var opts = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase($"order-command-tests-{Guid.NewGuid():N}")
                .Options;

            return new AppDbContext(opts);
        }

        private sealed class StubCurrentUser : ICurrentUser
        {
            public StubCurrentUser(int userId) => UserId = userId;
            public int UserId { get; }
        }
    }
}
