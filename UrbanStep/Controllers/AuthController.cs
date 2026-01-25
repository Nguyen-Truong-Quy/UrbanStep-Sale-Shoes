using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Account_UC;
using UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO;

namespace UrbanStep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Login_UC _loginUC;

        private readonly Refresh_UC _refreshUC;

        public AuthController(Login_UC loginUC, Refresh_UC refreshUC)
        {
            _loginUC = loginUC;
            _refreshUC = refreshUC;
        }

        [AllowAnonymous]
        [HttpPost("login")]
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

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(CancellationToken ct)
        {
            if (!Request.Cookies.TryGetValue("refresh_token", out var rt) || string.IsNullOrWhiteSpace(rt))
                return Unauthorized();

            var r = await _refreshUC.HandleAsync(rt, ct);
            if (r == null) return Unauthorized();

            SetRefreshCookie(r.RefreshTokenRaw, r.RefreshExpiresAt);

            return Ok(new { accessToken = r.AccessToken });
        }


        private void SetRefreshCookie(string refreshRaw, DateTime expiresAtUtc)
        {
            Response.Cookies.Append("refresh_token", refreshRaw, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,                 
                SameSite = SameSiteMode.Lax,  
                Expires = new DateTimeOffset(expiresAtUtc),
                Path = "/api/auth"
            });
        }
    }
}
