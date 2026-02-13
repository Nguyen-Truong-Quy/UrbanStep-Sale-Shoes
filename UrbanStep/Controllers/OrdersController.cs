using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.CancelOrder;
using UrbanStep.Application.UseCaseDTO.Order_DTO.DeleteOrder;
using UrbanStep.Application.UseCaseDTO.Order_DTO.GetOrderByID;
using UrbanStep.Application.UseCaseDTO.Order_DTO.GetOrdersList;
using UrbanStep.Application.UseCaseDTO.Order_DTO.UpdateOrder;
using UrbanStep.Application.Usecase.Order_UC;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public sealed class OrdersController : ControllerBase
    {
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetList(
        [FromServices] GetOrdersList_UC uc,
        CancellationToken ct,
        [FromQuery] OrderStatus? statusFilter,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
        {
            var result = await uc.HandleAsync(new InputGetOrdersList(statusFilter, pageNumber, pageSize), ct);
            return Ok(result);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromRoute] int id,
            [FromServices] GetOrderById_UC uc,
            CancellationToken ct = default)
        {
            var result = await uc.HandleAsync(new InputGetOrderByID(id), ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] OrderInputDTO input,
            [FromServices] CreateOrder_UC uc,
            CancellationToken ct = default)
        {
            var result = await uc.HandleAsync(input, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.OrderID }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] InputUpdateOrderByIdOrderCustomer input,
            [FromServices] UpdateOrderByIdOrderCustomer_UC uc,
            CancellationToken ct = default)
        {
            if (input.OrderID != id)
                input = input with { OrderID = id };

            var result = await uc.HandleAsync(input, ct);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteOrderById_UC uc,
            CancellationToken ct = default)
        {
            var ok = await uc.HandleAsync(new InputDeleteOrderByID(id), ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(
            [FromRoute] int id,
            [FromBody] InputCancelOrder body,
            [FromServices] CancelOrder_UC uc,
            CancellationToken ct = default)
        {
            var result = await uc.HandleAsync(body with { OrderID = id }, ct);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
