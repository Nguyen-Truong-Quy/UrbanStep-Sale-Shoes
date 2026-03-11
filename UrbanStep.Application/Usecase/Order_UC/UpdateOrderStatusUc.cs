using UrbanStep.Application.Abstractions.Events;
using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Events;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.State_interface;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class UpdateOrderStatusUc
    {
        private readonly IRepository<Order, int> _orderRepo;
        private readonly IReadOnlyCollection<IOrderState> _states;
        private readonly IAppLogger<UpdateOrderStatusUc> _logger;
        private readonly IAppEventDispatcher _eventDispatcher;

        public UpdateOrderStatusUc(
            IRepository<Order, int> orderRepo,
            IEnumerable<IOrderState> states,
            IAppLogger<UpdateOrderStatusUc> logger,
            IAppEventDispatcher eventDispatcher)
        {
            _orderRepo = orderRepo;
            _states = states.ToArray();
            _logger = logger;
            _eventDispatcher = eventDispatcher;
        }

        public async Task ExecuteAsync(
            UpdateOrderStatusRequest req,
            ActorRole actorRole,
            CancellationToken ct = default)
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object?>
            {
                ["module"] = "Order",
                ["useCase"] = nameof(UpdateOrderStatusUc),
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
