using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Account_UC;
using UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO;

namespace UrbanStep.Controllers
{
    [ApiController]
    [Route("api/login")]
    public class LoginController : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(
           [FromBody] LoginInputDTO input,       // Nhận Email + Pass
           [FromServices] Login_UC uc,           // Gọi UseCase xử lý
           CancellationToken ct)
        {
            try
            {
                // Gọi UseCase: Kiểm tra pass, tạo Token
                var result = await uc.HandleAsync(input, ct);

                // Thành công: Trả về 200 OK + Token
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Thất bại (Sai pass, không tìm thấy email): Trả về 401 Unauthorized
                // Frontend sẽ dựa vào mã 401 này để báo "Sai tài khoản hoặc mật khẩu"
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
