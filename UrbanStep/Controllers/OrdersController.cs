using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrbanStep.Application.Usecase.Order_UC;
using UrbanStep.Application.Usecase.Order_UC.StatePattern.Context;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancleOrderBody_DTO;
using UrbanStep.Application.UseCaseDTO.OrderDTO.GetAllOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateStatusOrderBody;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly GetOrderDetailsUc _getDetailsUc;
        private readonly UpdateOrderStatusUc _updateStatusUc;
        private readonly CancelOrderUC _cancelUc;
        private readonly GetOrdersUc _getOrdersUc;

        public OrdersController(
            GetOrdersUc getOrdersUc,
            GetOrderDetailsUc getDetailsUc,
            UpdateOrderStatusUc updateStatusUc,
            CancelOrderUC cancelUc)
        {
            _getOrdersUc = getOrdersUc;
            _getDetailsUc = getDetailsUc;
            _updateStatusUc = updateStatusUc;
            _cancelUc = cancelUc;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetOrdersQuery query, CancellationToken ct)
        {
            var res = await _getOrdersUc.ExecuteAsync(query, ct);
            return Ok(res);
        }

        // GET: /api/orders/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetails([FromRoute] int id, CancellationToken ct)
        {
            try
            {
                var order = await _getDetailsUc.ExecuteAsync(id, ct);
                return Ok(order); // bạn muốn DTO thì đổi UC trả DTO
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // PUT: /api/orders/{id}/status
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            [FromRoute] int id,
            [FromBody] UpdateOrderStatusBody body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var actorRole = ResolveActorRole(User);

                await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequest
                {
                    OrderID = id,
                    NewStatus = body.NewStatus,
                    Note = body.Note
                }, actorRole, ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: /api/orders/{id}/start-delivery
        [HttpPut("{id:int}/start-delivery")]
        public async Task<IActionResult> StartDelivery(
            [FromRoute] int id,
            [FromBody] NoteBody body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var actorRole = ResolveActorRole(User);
                await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequest
                {
                    OrderID = id,
                    NewStatus = OrderStatus.DangGiao,
                    Note = body?.Note
                }, actorRole, ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: /api/orders/{id}/complete-delivery
        [HttpPut("{id:int}/complete-delivery")]
        public async Task<IActionResult> CompleteDelivery(
            [FromRoute] int id,
            [FromBody] NoteBody body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var actorRole = ResolveActorRole(User);
                await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequest
                {
                    OrderID = id,
                    NewStatus = OrderStatus.DaGiaoThanhCong,
                    Note = body?.Note
                }, actorRole, ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: /api/orders/{id}/cancel
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(
            [FromRoute] int id,
            [FromBody] CancelOrderBody body,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var actorRole = ResolveActorRole(User);
                await _cancelUc.ExecuteAsync(new CancelOrderRequest
                {
                    OrderID = id,
                    Reason = body.Reason
                }, actorRole, ct);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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
