using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Account_UC.Auth;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Facebook_Login;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Google_Login;

namespace UrbanStep.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly GoogleLogin_UC _googleLoginUC;
        private readonly FacebookLogin_UC _facebookLoginUC;
        private readonly Logout_UC _logoutUC;

        public AuthController(
            GoogleLogin_UC googleLoginUC,
            FacebookLogin_UC facebookLoginUC,
            Logout_UC logoutUC)
        {
            _googleLoginUC = googleLoginUC;
            _facebookLoginUC = facebookLoginUC;
            _logoutUC = logoutUC;
        }

        [HttpPost("google-login")]
        [AllowAnonymous]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request, CancellationToken ct)
        {
            try
            {
                const string hardCodedClientId = "491918035731-072h34d4osct6ge274f0l6sh95pjb56s.apps.googleusercontent.com";
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new List<string> { hardCodedClientId }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);

                var input = new GoogleLoginInputDTO(
                    payload.Email,
                    payload.Name,
                    payload.Subject,
                    payload.Picture
                );

                var result = await _googleLoginUC.HandleAsync(input, ct);
                SetRefreshCookie(result.RefreshTokenRaw, result.RefreshExpiresAt);

                return Ok(new
                {
                    accessToken = result.AccessToken,
                    accountId = result.AccountId,
                    email = result.Email,
                    role = result.RoleName,
                    avatar = result.Avatar
                });
            }
            catch (InvalidJwtException ex)
            {
                return BadRequest(new { message = "Google token khong hop le: " + ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login-facebook")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginFacebook([FromBody] FacebookLoginInputDTO input, CancellationToken ct)
        {
            try
            {
                var result = await _facebookLoginUC.HandleAsync(input, ct);
                SetRefreshCookie(result.RefreshTokenRaw, result.RefreshExpiresAt);

                return Ok(new
                {
                    accessToken = result.AccessToken,
                    accountId = result.AccountId,
                    email = result.Email,
                    role = result.RoleName,
                    avatar = result.Avatar
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            var refreshToken = Request.Cookies["refresh_token"];
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _logoutUC.HandleAsync(refreshToken, ct);
            }

            Response.Cookies.Delete("refresh_token", new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

            return Ok(new { message = "Logged out successfully" });
        }

        private void SetRefreshCookie(string refreshRaw, DateTime expiresAtUtc)
        {
            Response.Cookies.Append("refresh_token", refreshRaw, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = new DateTimeOffset(expiresAtUtc),
                Path = "/"
            });
        }
    }
}
