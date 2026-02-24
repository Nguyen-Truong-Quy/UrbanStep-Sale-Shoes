using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using UrbanStep.Application.Usecase.Account_UC.Auth;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Facebook_Login;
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

        private readonly GoogleLogin_UC _googleLoginUC;

        private readonly IConfiguration _config;
        
        private readonly Logout_UC _logoutUC;
        private readonly FacebookLogin_UC _facebookLoginUC;

        public AuthController(
            Login_UC loginUC,
            Register_UC register_UC,
            IConfiguration config,
            GoogleLogin_UC googleLoginUC,
            FacebookLogin_UC facebookLoginUC,
            Logout_UC logoutUC)
        {
            _loginUC = loginUC;
            _register_UC = register_UC;
            _config = config;
            _googleLoginUC = googleLoginUC;
            _facebookLoginUC = facebookLoginUC;
            _logoutUC = logoutUC;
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
                identifer = r.identifier,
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
                string hardCodedClientId = "491918035731-072h34d4osct6ge274f0l6sh95pjb56s.apps.googleusercontent.com";
                // 1. Validate
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string> { hardCodedClientId }
                };
                var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);

                // 2. Input DTO
                var ucInput = new GoogleLoginInputDTO(
                    payload.Email,
                    payload.Name,
                    payload.Subject,
                    payload.Picture
                );

                // 3. Gọi UseCase (kết quả trả về giờ là DTO mới có Avatar)
                var result = await _googleLoginUC.HandleAsync(ucInput, ct);

                // 4. Set Cookie
                SetRefreshCookie(result.RefreshTokenRaw, result.RefreshExpiresAt);

                // 5. Return
                return Ok(new
                {
                    accessToken = result.AccessToken,
                    accountId = result.AccountId,
                    email = result.Email,
                    role = result.RoleName,
                    avatar = result.Avatar // <--- Trả về Avatar cho Frontend
                });
            }
            catch (InvalidJwtException ex) // Bắt lỗi JWT cụ thể để dễ debug
            {
                return BadRequest(new { message = "Token Google không hợp lệ: " + ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            // 1. Lấy refresh token từ cookie
            var refreshToken = Request.Cookies["refresh_token"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                // 2. Gọi UseCase để vô hiệu hóa token trong DB (Optional nhưng nên làm)
                // Bạn có thể inject Logout_UC vào đây
                await _logoutUC.HandleAsync(refreshToken, ct);
            }

            // 3. Xóa cookie ở trình duyệt bằng cách cho hết hạn ngay lập tức
            Response.Cookies.Delete("refresh_token", new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // Để true nếu dùng HTTPS
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("login-facebook")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginFacebook([FromBody] FacebookLoginInputDTO input)
        {
            try
            {
                // 1. Gọi UseCase xử lý
                var result = await _facebookLoginUC.HandleAsync(input, CancellationToken.None);

                // 2. QUAN TRỌNG: Lưu Refresh Token vào HttpOnly Cookie
                // Nếu thiếu dòng này, người dùng F5 sẽ bị mất đăng nhập sau khi AccessToken hết hạn
                SetRefreshCookie(result.RefreshTokenRaw, result.RefreshExpiresAt);

                // 3. Trả về kết quả JSON thống nhất với GoogleLogin
                return Ok(new
                {
                    accessToken = result.AccessToken,
                    accountId = result.AccountId,
                    email = result.Email,
                    role = result.RoleName,
                    avatar = result.Avatar // Trả về Avatar để hiển thị
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
