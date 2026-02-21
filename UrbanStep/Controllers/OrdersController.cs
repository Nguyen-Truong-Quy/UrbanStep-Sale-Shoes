using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Order_UC;
using UrbanStep.Application.UseCaseDTO.OrderDTO.CancelOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.GetAllOrder;
using UrbanStep.Application.UseCaseDTO.OrderDTO.UpdateOrder;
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
                await _updateStatusUc.ExecuteAsync(new UpdateOrderStatusRequest
                {
                    OrderID = id,
                    NewStatus = body.NewStatus,
                    Note = body.Note
                }, ct);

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
                await _cancelUc.ExecuteAsync(new CancelOrderRequest
                {
                    OrderID = id,
                    Reason = body.Reason
                }, ct);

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
    }

    // ===== Request body models (input from client) =====

    public sealed class UpdateOrderStatusBody
    {
        public OrderStatus NewStatus { get; set; }
        public string? Note { get; set; }
    }

    public sealed class CancelOrderBody
    {
        public string Reason { get; set; } = default!;
    }
}
