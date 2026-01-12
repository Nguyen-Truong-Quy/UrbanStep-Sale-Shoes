using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.OrderDetail_DTO;
using UrbanStep.Application.UseCaseDTO.OrderDetails_DTO.DeleteOrderDetails;
using UrbanStep.Application.UseCaseDTO.OrderDetails_DTO.getOrderDetailsByID;
using UrbanStep.Application.UseCaseDTO.OrderDetails_DTO.UpdateOrderDetails;
using UrbanStep.Application.Usecase.OrderDetail_UC;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/order-details")]
    public sealed class OrderDetailsController : ControllerBase
    {
        // GET: api/order-details/by-order/5
        [HttpGet("by-order/{orderId:int}")]
        public async Task<IActionResult> GetByOrder(
            [FromRoute] int orderId,
            [FromServices] GetOrderDetailsByOrderId_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(orderId, ct);
            return Ok(result);
        }

        // GET: api/order-details/by-id?orderId=5&productVariantId=10&productId=123
        [HttpGet("by-id")]
        public async Task<IActionResult> GetById(
            [FromQuery] int orderId,
            [FromQuery] int productVariantId,
            [FromQuery] long? productId,
            [FromServices] GetOrderDetailById_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new InputGetOrderDetailsById(orderId, productId, productVariantId), ct);
            return Ok(result);
        }

        // POST: api/order-details/{orderId}
        [HttpPost("{orderId:int}")]
        public async Task<IActionResult> Create(
            [FromRoute] int orderId,
            [FromBody] OrderDetailInputDTO input,
            [FromServices] CreateOrderDetail_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(orderId, input, ct);

            // Location trỏ về by-id
            return CreatedAtAction(nameof(GetById),
                new { orderId = result.OrderID, productVariantId = result.ProductVariantID, productId = result.ProductID },
                result);
        }

        // PUT: api/order-details/{orderId}/{productVariantId}?productId=123
        [HttpPut("{orderId:int}/{productVariantId:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int orderId,
            [FromRoute] int productVariantId,
            [FromQuery] long? productId,
            [FromBody] InputUpdateOrderDetails input,
            [FromServices] UpdateOrderDetail_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(orderId, productId, productVariantId, input, ct);
            return Ok(result);
        }

        // DELETE: api/order-details?orderId=5&productVariantId=10&productId=123
        [HttpDelete]
        public async Task<IActionResult> Delete(
            [FromQuery] int orderId,
            [FromQuery] int productVariantId,
            [FromQuery] long? productId,
            [FromServices] DeleteOrderDetail_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new InputDeleteOrderDetails(orderId, productId, productVariantId), ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
