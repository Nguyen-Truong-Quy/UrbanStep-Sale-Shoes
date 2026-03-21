using UrbanStep.Application.Patterns.Observer.Abstractions;
using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Patterns.Observer.Events;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Patterns.Orders.State.Context;
using UrbanStep.Application.Patterns.Orders.State.Abstractions;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class CancelOrderUC
    {
        private readonly IRepository<Order, int> _orderRepo;
        private readonly IReadOnlyCollection<IOrderState> _states;
        private readonly IAppLogger<CancelOrderUC> _logger;
        private readonly IAppEventDispatcher _eventDispatcher;

        public CancelOrderUC(
            IRepository<Order, int> orderRepo,
            IEnumerable<IOrderState> states,
            IAppLogger<CancelOrderUC> logger,
            IAppEventDispatcher eventDispatcher)
        {
            _orderRepo = orderRepo;
            _states = states.ToArray();
            _logger = logger;
            _eventDispatcher = eventDispatcher;
        }

        public async Task ExecuteAsync(
            CancelOrderRequestDTO req,
            ActorRole actorRole,
            CancellationToken ct = default)
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object?>
            {
                ["module"] = "Order",
                ["useCase"] = nameof(CancelOrderUC),
                ["orderId"] = req.OrderID,
                ["actorRole"] = actorRole
            });

            _logger.LogInformation("Cancel order started. OrderId={OrderId}, ActorRole={ActorRole}", req.OrderID, actorRole);

            try
            {
                if (string.IsNullOrWhiteSpace(req.Reason))
                    throw new ArgumentException("Cancel reason is required.", nameof(req.Reason));

                var order = await _orderRepo.GetByIdAsync(req.OrderID, ct);
                if (order is null)
                {
                    _logger.LogWarning(null, "Cancel order target not found. OrderId={OrderId}", req.OrderID);
                    throw new KeyNotFoundException($"Order '{req.OrderID}' not found.");
                }

                if (!order.Status)
                {
                    _logger.LogWarning(null, "Cancel order rejected because order inactive. OrderId={OrderId}", req.OrderID);
                    throw new InvalidOperationException("Order is inactive, cannot cancel.");
                }

                var ctx = new OrderStateContext(order.OrderStatus, _states);
                var oldStatus = order.OrderStatus;
                var next = await ctx.TransitAsync(OrderAction.Cancel, actorRole, order, ct);

                ctx.MoveTo(next);
                order.OrderStatus = next;

                var stamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                var cancelNote = $"[{stamp}] CANCEL. Reason: {req.Reason}";
                order.OrderNote = string.IsNullOrWhiteSpace(order.OrderNote)
                    ? cancelNote
                    : $"{order.OrderNote}\n{cancelNote}";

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

                _logger.LogInformation("Cancel order succeeded. OrderId={OrderId}", req.OrderID);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Cancel order failed due to invalid input. OrderId={OrderId}", req.OrderID);
                throw;
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cancel order failed because order was not found. OrderId={OrderId}", req.OrderID);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Cancel order business validation failed. OrderId={OrderId}", req.OrderID);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cancel order failed unexpectedly. OrderId={OrderId}", req.OrderID);
                throw;
            }
        }
    }
}




