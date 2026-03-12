using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims; // Cần thêm cái này để check ID người dùng
using UrbanStep.Application.Usecase.Customer_UC;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByID;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByUserID;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    // BỎ [Authorize(Roles = "Admin")] Ở ĐÂY để Customer có thể truy cập được
    [Authorize]
    public sealed class CustomersController : ControllerBase
    {
        public sealed class UpdateMyCustomerBody
        {
            public string Name { get; set; } = string.Empty;
            public string Sdt { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
        }

        // 1) GET ALL: Chỉ Admin mới được xem danh sách
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllCustomers_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        // 2) GET BY ID: Chỉ Admin mới được xem chi tiết bất kỳ ai
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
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

        // 3) GET BY USER ID: Customer tự xem của mình HOẶC Admin xem
        [HttpGet("by-user/{userId:int}")]
        // Không để Roles="Admin" ở đây, chỉ cần đã đăng nhập là được vào
        public async Task<IActionResult> GetByUserId(
            [FromRoute] int userId,
            [FromServices] GetCustomerByUserId_UC uc,
            CancellationToken ct)
        {
            // --- BẢO MẬT QUAN TRỌNG ---
            // Ngăn chặn Customer A nhập ID của Customer B để xem trộm
            // Lấy ID của người đang đăng nhập từ Token
            var currentUserIdStr = User.FindFirst("AccountId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (currentUserIdStr != null)
            {
                int currentId = int.Parse(currentUserIdStr);

                // Nếu không phải Admin VÀ ID muốn xem khác ID đang đăng nhập -> Chặn
                if (currentUserRole != "Admin" && currentId != userId)
                {
                    return Forbid(); // Trả về 403: Mày không có quyền xem thông tin thằng khác
                }
            }
            // ---------------------------

            var result = await uc.HandleAsync(new CustomerGetCustomerByUserID_Request(userId), ct);

            // Nếu list rỗng (chưa tạo profile customer)
            if (result == null || result.Count == 0)
            {
                // Tùy logic, có thể trả về NotFound hoặc mảng rỗng
                // return NotFound("Chưa có thông tin khách hàng");
            }

            return Ok(result);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyInfo(
            [FromBody] UpdateMyCustomerBody body,
            [FromServices] UpdateMyCustomerInfo_UC uc,
            CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(body.Name, body.Sdt, body.Address, ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
