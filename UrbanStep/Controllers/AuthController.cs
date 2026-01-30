using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using UrbanStep.Application.Usecase.Account_UC;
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

        public AuthController(Login_UC loginUC, Register_UC register_UC)
        {
            _loginUC = loginUC;
            _register_UC = register_UC;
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
                email = r.Email,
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
    }
}
