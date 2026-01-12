using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.DeleteCustomerDTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByID;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByUserID;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.UpdateCustomerDTO;
using UrbanStep.Application.Usecase.Customer_UC;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public sealed class CustomersController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllCustomers_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromRoute] int id,
            [FromServices] GetCustomerById_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new InputGetCustomerByID(id), ct);
            return Ok(result);
        }

        [HttpGet("by-user/{userId:int}")]
        public async Task<IActionResult> GetByUserId(
            [FromRoute] int userId,
            [FromServices] GetCustomerByUserId_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new CustomerGetCustomerByUserID_Request(userId), ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CustomerInputDTO input,
            [FromServices] CreateCustomer_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.IDCustomer }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] InputUpdateCustomerDTO input,
            [FromServices] UpdateCustomer_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(id, input, ct);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteCustomer_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new DeleteCustomerByID(id), ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
