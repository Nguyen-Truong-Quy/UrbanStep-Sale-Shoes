using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Customer_UC;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByID;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByUserID;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize(Roles = "Admin")]
    public sealed class CustomersController : ControllerBase
    {
        // 1) GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllCustomers_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        // 2) GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromRoute] int id,
            [FromServices] GetCustomerById_UC uc,
            CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(new InputGetCustomerByID(id), ct);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // 3) GET BY USER ID (Cho Customer xem profile của chính mình)
        [HttpGet("by-user/{userId:int}")]
        public async Task<IActionResult> GetByUserId(
            [FromRoute] int userId,
            [FromServices] GetCustomerByUserId_UC uc,
            CancellationToken ct)
        {

            var result = await uc.HandleAsync(new CustomerGetCustomerByUserID_Request(userId), ct);
            return Ok(result);
        }

        // UPDATE ( Sử dụng ticket + giới hạn thông tin chỉnh sửa )
    }
}