using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Interface.Email;
using UrbanStep.Application.UseCaseDTO.Account_DTO.ResetPassword_DTO;
using UrbanStep.Application.UseCaseDTO.EmailDTO;

namespace UrbanStep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForgetPasswordController : ControllerBase
    {
        private readonly IOTP_Verify_UC _otpUc;

        private readonly IResetPasswordUseCase _reset;

        public ForgetPasswordController(IOTP_Verify_UC otpUc, IResetPasswordUseCase reset)
        {
            _otpUc = otpUc;

            _reset = reset;
        }

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOtp([FromBody] RequestOtpDto dto, CancellationToken ct)
        {
            await _otpUc.RequestOtpAsync(dto.Email, ct);
            return Ok();
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto, CancellationToken ct)
        {
            await _otpUc.VerifyOtpAsync(dto.Email, dto.Otp, ct);
            return Ok();
        }

        [HttpPost("reset")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto, CancellationToken ct)
        {
            await _reset.ResetAsync(dto.Email, dto.Otp, dto.NewPassword, ct);
            return Ok(new { message = "Đổi mật khẩu thành công." });
        }
    }
}
