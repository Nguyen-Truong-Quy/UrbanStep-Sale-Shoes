using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrbanStep.Application.UseCaseDTO.OrderDTO.Commands;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancleOrderBody_DTO;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CheckoutCod;
using UrbanStep.Application.UseCaseDTO.OrderDTO.GetAllOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateStatusOrderBody;
using UrbanStep.Application.UseCase.Order_UC;
using UrbanStep.Application.Usecase.Order_UC;
using UrbanStep.Application.Usecase.Order_UC.CommandPattern;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly GetOrderDetailsUc _getDetailsUc;
        private readonly UpdateOrderStatus_UC _updateStatusUc;
        private readonly CancelOrderUC _cancelUc;
        private readonly GetOrdersUc _getOrdersUc;
        private readonly GetMyOrdersUc _getMyOrdersUc;
        private readonly CheckoutCodUc _checkoutCodUc;
        private readonly GetMyOrderDetailsUc _getMyOrderDetailsUc;
        private readonly OrderCommandInvoker _commandInvoker;

        public OrdersController(
            GetOrdersUc getOrdersUc,
            GetMyOrdersUc getMyOrdersUc,
            GetOrderDetailsUc getDetailsUc,
            GetMyOrderDetailsUc getMyOrderDetailsUc,
            UpdateOrderStatus_UC updateStatusUc,
            CancelOrderUC cancelUc,
            CheckoutCodUc checkoutCodUc,
            OrderCommandInvoker commandInvoker)
        {
            _getOrdersUc = getOrdersUc;
            _getMyOrdersUc = getMyOrdersUc;
            _getDetailsUc = getDetailsUc;
            _getMyOrderDetailsUc = getMyOrderDetailsUc;
            _updateStatusUc = updateStatusUc;
            _cancelUc = cancelUc;
            _checkoutCodUc = checkoutCodUc;
            _commandInvoker = commandInvoker;
        }

        [Authorize]
        [HttpPost("checkout-cod")]
        public async Task<IActionResult> CheckoutCod([FromBody] CheckoutCodBodyDTO? body, CancellationToken ct)
        {
            try
            {
                var res = await _checkoutCodUc.ExecuteAsync(body?.OrderNote, ct);
                return Ok(res);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetOrdersQueryDTO query, CancellationToken ct)
        {
            var res = await _getOrdersUc.ExecuteAsync(query, ct);
            return Ok(res);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders(
            [FromQuery] GetOrdersQueryDTO query,
            CancellationToken ct)
        {
            try
            {
                var res = await _getMyOrdersUc.ExecuteAsync(query, ct);
                return Ok(res);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetails(
            [FromRoute] int id,
            CancellationToken ct)
        {
            try
            {
                var isAuthenticatedCustomer =
                    User?.Identity?.IsAuthenticated == true &&
                    ResolveActorRole(User) == ActorRole.Customer;

                var order = isAuthenticatedCustomer
                    ? await _getMyOrderDetailsUc.ExecuteAsync(id, ct)
                    : await _getDetailsUc.ExecuteAsync(id, ct);

                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("{id:int}/commands/add-item")]
        public async Task<IActionResult> AddItemCommand(
            [FromRoute] int id,
            [FromBody] AddOrderItemCommandBodyDTO body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var command = new AddOrderItemCommand(
                orderId: id,
                productId: body.ProductId,
                productVariantId: body.ProductVariantId,
                quantity: body.Quantity,
                unitPrice: body.UnitPrice,
                discount: body.Discount,
                sku: body.SKU,
                name: body.Name,
                optionSummary: body.OptionSummary,
                imageUrl: body.ImageUrl);

            await _commandInvoker.ExecuteAsync(id, command, ct);
            return Ok(new { orderId = id, command = nameof(AddOrderItemCommand), status = "Executed" });
        }

        [Authorize]
        [HttpPost("{id:int}/commands/undo")]
        public async Task<IActionResult> UndoCommand([FromRoute] int id, CancellationToken ct)
        {
            try
            {
                await _commandInvoker.UndoAsync(id, ct);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            [FromRoute] int id,
            [FromBody] UpdateOrderStatusBodyDTO body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var actorRole = ResolveActorRole(User);
            await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequestDTO
            {
                OrderID = id,
                NewStatus = body.NewStatus,
                Note = body.Note
            }, actorRole, ct);

            return NoContent();
        }

        [Authorize]
        [HttpPut("{id:int}/start-delivery")]
        public async Task<IActionResult> StartDelivery(
            [FromRoute] int id,
            [FromBody] NoteBody body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var actorRole = ResolveActorRole(User);
            await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequestDTO
            {
                OrderID = id,
                NewStatus = OrderStatus.DangGiao,
                Note = body?.Note
            }, actorRole, ct);

            return NoContent();
        }

        [Authorize]
        [HttpPut("{id:int}/complete-delivery")]
        public async Task<IActionResult> CompleteDelivery(
            [FromRoute] int id,
            [FromBody] NoteBody body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var actorRole = ResolveActorRole(User);
            await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequestDTO
            {
                OrderID = id,
                NewStatus = OrderStatus.DaGiaoThanhCong,
                Note = body?.Note
            }, actorRole, ct);

            return NoContent();
        }

        [Authorize]
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(
            [FromRoute] int id,
            [FromBody] CancelOrderBodyDTO body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var actorRole = ResolveActorRole(User);
            await _cancelUc.ExecuteAsync(new CancelOrderRequestDTO
            {
                OrderID = id,
                Reason = body.Reason
            }, actorRole, ct);

            return NoContent();
        }

        private static ActorRole ResolveActorRole(ClaimsPrincipal user)
        {
            var role = user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
            return role switch
            {
                "Admin" => ActorRole.Admin,
                "Staff" => ActorRole.Staff,
                "Shipper" => ActorRole.Shipper,
                _ => ActorRole.Customer
            };
        }
    }

    public sealed class NoteBody
    {
        public string? Note { get; set; }
    }
}

