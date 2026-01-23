using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Customer_UC;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.DeleteCustomerDTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByID;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByUserID;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.UpdateCustomerDTO;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize(Roles = "Admin")]
    public sealed class CustomersController : ControllerBase
    {
        // 1) GET ALL
        [HttpGet]
        // [Authorize(Roles = "Admin,Staff")] // Tùy chọn: Chỉ nhân viên mới xem được hết danh sách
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
            // Bảo mật: Kiểm tra xem User đang đăng nhập có đúng là userId này không
            // var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            // if (!User.IsInRole("Admin") && currentUserId != userId) return Forbid();

            var result = await uc.HandleAsync(new CustomerGetCustomerByUserID_Request(userId), ct);
            return Ok(result);
        }

        // 4) CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CustomerInputDTO input,
            [FromServices] CreateCustomer_UC uc,
            CancellationToken ct)
        {
            // Lưu ý: CustomerInputDTO có thể có Rank, nhưng trong CreateCustomer_UC 
            // chúng ta đang gọi Customer.create() (mặc định Standard).
            // Nếu muốn cho phép tạo VIP ngay từ đầu thì cần sửa UseCase, 
            // còn hiện tại nó sẽ tự động là Standard -> An toàn.

            var result = await uc.HandleAsync(input, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.IDCustomer }, result);
        }

        // 5) UPDATE (QUAN TRỌNG NHẤT)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] InputUpdateCustomerDTO input,
            [FromServices] UpdateCustomer_UC uc,
            CancellationToken ct)
        {
            // --- LOGIC BẢO MẬT: CHẶN HACK RANK ---
            // Nếu người dùng KHÔNG PHẢI ADMIN mà cố tình gửi Rank lên để hack
            //if (!User.IsInRole("Admin") && input.Rank.HasValue)
            //{
            //    // Dùng từ khóa 'with' của record để tạo bản copy với Rank = null
            //    // Nghĩa là: "Dù bạn gửi Rank gì, tôi cũng coi như bạn không gửi"
            //    input = input with { Rank = null };
            //}

            try
            {
                var result = await uc.HandleAsync(id, input, ct);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 6) DELETE
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")] // Chỉ Admin mới được xóa Customer
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteCustomer_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new DeleteCustomerByID(id), ct);
            return ok ? NoContent() : NotFound(new { message = "Không tìm thấy Customer để xóa" });
        }
    }
}