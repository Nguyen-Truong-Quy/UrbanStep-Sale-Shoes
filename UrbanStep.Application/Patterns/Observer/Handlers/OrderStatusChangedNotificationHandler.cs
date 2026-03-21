using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Patterns.Observer.Abstractions;
using UrbanStep.Application.Patterns.Observer.Events;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.ENotification;

namespace UrbanStep.Application.Patterns.Observer.Handlers
{
    public sealed class OrderStatusChangedNotificationHandler : IAppEventHandler<OrderStatusChangedEvent>
    {
        private readonly IRepository<Customer, int> _customerRepo;
        private readonly IRepository<Notification, long> _notificationRepo;

        public OrderStatusChangedNotificationHandler(
            IRepository<Customer, int> customerRepo,
            IRepository<Notification, long> notificationRepo)
        {
            _customerRepo = customerRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task HandleAsync(OrderStatusChangedEvent appEvent, CancellationToken ct = default)
        {
            var accountId = await _customerRepo.Query(asNoTracking: true)
                .Where(x => x.CustomerID == appEvent.CustomerId)
                .Select(x => (int?)x.IDAccount)
                .FirstOrDefaultAsync(ct);

            if (!accountId.HasValue || accountId.Value <= 0)
                return;

            var notification = new Notification
            {
                AccountId = accountId.Value,
                SubjectType = NotificationSubjectType.Order,
                SubjectId = appEvent.OrderId,
                Title = "Order status updated",
                Description = $"Order #{appEvent.OrderId} changed from {appEvent.OldStatus} to {appEvent.NewStatus}.",
                CreatedAt = appEvent.ChangedAt,
                IsRead = false
            };

            await _notificationRepo.AddAsync(notification, ct);
        }
    }
}

