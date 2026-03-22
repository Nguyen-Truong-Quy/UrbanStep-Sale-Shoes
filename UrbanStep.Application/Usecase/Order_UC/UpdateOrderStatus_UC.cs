using UrbanStep.Application.Patterns.Observer.Abstractions;
using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Patterns.Observer.Events;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCase.Customer_UC.Loyalty;
using UrbanStep.Application.Patterns.Orders.State.Context;
using UrbanStep.Application.Patterns.Orders.State.Abstractions;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.E_Order;
using Microsoft.EntityFrameworkCore;

namespace UrbanStep.Application.UseCase.Order_UC
{
    public sealed class UpdateOrderStatus_UC
    {
        private readonly IRepository<Order, int> _orderRepo;
        private readonly IRepository<Customer, int> _customerRepo;
        private readonly IReadOnlyCollection<IOrderState> _states;
        private readonly IAppLogger<UpdateOrderStatus_UC> _logger;
        private readonly IAppEventDispatcher _eventDispatcher;
        private readonly CustomerLoyaltyPolicy _loyaltyPolicy;

        public UpdateOrderStatus_UC(
            IRepository<Order, int> orderRepo,
            IRepository<Customer, int> customerRepo,
            IEnumerable<IOrderState> states,
            IAppLogger<UpdateOrderStatus_UC> logger,
            IAppEventDispatcher eventDispatcher,
            CustomerLoyaltyPolicy loyaltyPolicy)
        {
            _orderRepo = orderRepo;
            _customerRepo = customerRepo;
            _states = states.ToArray();
            _logger = logger;
            _eventDispatcher = eventDispatcher;
            _loyaltyPolicy = loyaltyPolicy;
        }

        public async Task ExecuteAsync(
            UpdateOrderStatusRequestDTO req,
            ActorRole actorRole,
            CancellationToken ct = default)
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object?>
            {
                ["module"] = "Order",
                ["useCase"] = nameof(UpdateOrderStatus_UC),
                ["orderId"] = req.OrderID,
                ["targetStatus"] = req.NewStatus,
                ["actorRole"] = actorRole
            });

            _logger.LogInformation(
                "Update order status started. OrderId={OrderId}, TargetStatus={TargetStatus}, ActorRole={ActorRole}",
                req.OrderID,
                req.NewStatus,
                actorRole);

            try
            {
                var order = await _orderRepo.GetByIdAsync(req.OrderID, ct);
                if (order is null)
                {
                    _logger.LogWarning(null, "Update order status target not found. OrderId={OrderId}", req.OrderID);
                    throw new KeyNotFoundException($"Order '{req.OrderID}' not found.");
                }

                if (!order.Status)
                {
                    _logger.LogWarning(null, "Update order status rejected because order inactive. OrderId={OrderId}", req.OrderID);
                    throw new InvalidOperationException("Order is inactive, cannot update.");
                }

                var ctx = new OrderStateContext(order.OrderStatus, _states);
                var action = MapAction(req.NewStatus);
                var oldStatus = order.OrderStatus;
                var next = await ctx.TransitAsync(action, actorRole, order, ct);

                ctx.MoveTo(next);

                order.OrderStatus = next;

                if (oldStatus != next && next == OrderStatus.DaGiaoThanhCong)
                {
                    var customer = await _customerRepo.Query(asNoTracking: false)
                        .FirstOrDefaultAsync(x => x.CustomerID == order.IDCustomer, ct);

                    if (customer != null)
                    {
                        var earnedPoint = _loyaltyPolicy.CalculateEarnedPoints(order.GrandTotal);
                        customer.MemberPoint = earnedPoint >= int.MaxValue - customer.MemberPoint
                            ? int.MaxValue
                            : customer.MemberPoint + earnedPoint;
                        customer.Rank = _loyaltyPolicy.ResolveRank(customer.MemberPoint);
                        _customerRepo.Update(customer);
                    }
                }

                if (!string.IsNullOrWhiteSpace(req.Note))
                {
                    var stamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                    order.OrderNote = string.IsNullOrWhiteSpace(order.OrderNote)
                        ? $"[{stamp}] Status -> {req.NewStatus}. Note: {req.Note}"
                        : $"{order.OrderNote}\n[{stamp}] Status -> {req.NewStatus}. Note: {req.Note}";
                }

                _orderRepo.Update(order);

                if (oldStatus != next)
                {
                    await _eventDispatcher.PublishAsync(
                        new OrderStatusChangedEvent(
                            order.OrderID,
                            order.IDCustomer,
                            oldStatus,
                            next,
                            DateTime.UtcNow),
                        ct);
                }

                await _orderRepo.SaveChangesAsync(ct);

                _logger.LogInformation(
                    "Update order status succeeded. OrderId={OrderId}, NewStatus={NewStatus}",
                    req.OrderID,
                    order.OrderStatus);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Update order status failed because order was not found. OrderId={OrderId}", req.OrderID);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Update order status business validation failed. OrderId={OrderId}", req.OrderID);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update order status failed unexpectedly. OrderId={OrderId}", req.OrderID);
                throw;
            }
        }

        private static OrderAction MapAction(OrderStatus target)
            => target switch
            {
                OrderStatus.DangDongGoi => OrderAction.Confirm,
                OrderStatus.DangGiao => OrderAction.ToDelivering,
                OrderStatus.DaGiaoThanhCong => OrderAction.Complete,
                OrderStatus.DaHuy => OrderAction.Cancel,
                _ => throw new InvalidOperationException($"Khong ho tro chuyen toi trang thai {target}")
            };
    }
}




