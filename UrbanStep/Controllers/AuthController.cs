using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using UrbanStep.Application.Usecase.Account_UC;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Google_Login;
using UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO;
using UrbanStep.Application.UseCaseDTO.Account_DTO.RegisterDTO;

namespace UrbanStep.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Login_UC _loginUC;

        private readonly Register_UC _register_UC;

        private readonly IConfiguration _config;

        public AuthController(Login_UC loginUC, Register_UC register_UC, IConfiguration config)
        {
            _loginUC = loginUC;
            _register_UC = register_UC;
            _config = config;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginInputDTO input, CancellationToken ct)
        {
            var r = await _loginUC.HandleAsync(input, ct);

            SetRefreshCookie(r.RefreshTokenRaw, r.RefreshExpiresAt);

            return Ok(new
            {
                accessToken = r.AccessToken,
                accountId = r.AccountId,
                username = r.userName,
                role = r.RoleName
            });
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO input,CancellationToken ct)
        {
            try
            {
                await _register_UC.HandleAsync(input, ct); // tạo Account + Customer
                return NoContent(); // 204 -> FE redirect qua login
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message, code = "VALIDATION_ERROR" });
            }
        }

        private void SetRefreshCookie(string refreshRaw, DateTime expiresAtUtc)
        {
            Response.Cookies.Append("refresh_token", refreshRaw, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = new DateTimeOffset(expiresAtUtc),
                Path = "/" //Sau này lên Production đổi lại /api/auth
            });
        }

        [HttpPost("google-login")]
        [AllowAnonymous]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request, CancellationToken ct)
        {
            try
            {
                // 1. Xác thực ID Token từ Google gửi lên
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string> { _config["Google:ClientId"] } // Phải là mã .apps.googleusercontent.com
                };
                var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);

                // 2. TODO: Gọi một Usecase để xử lý logic:
                // - Kiểm tra email payload.Email trong DB.
                // - Nếu chưa có tài khoản -> Tự động tạo tài khoản mới (Auto-register).
                // - Tạo cặp AccessToken và RefreshToken cho User này.

                // Giả sử bạn có một Usecase trả về kết quả tương tự Login_UC:
                // var result = await _googleLoginUC.HandleAsync(payload.Email, ct);

                // 3. Thiết lập Cookie cho Refresh Token giống như TokenController
                // SetRefreshCookie(result.RefreshTokenRaw, result.RefreshExpiresAt);

                return Ok(new
                {
                    // accessToken = result.AccessToken,
                    email = payload.Email,
                    name = payload.Name,
                    // role = result.RoleName
                });
            }
            catch (Exception)
            {
                return BadRequest("Xác thực Google thất bại");
            }
        }
    }
}
