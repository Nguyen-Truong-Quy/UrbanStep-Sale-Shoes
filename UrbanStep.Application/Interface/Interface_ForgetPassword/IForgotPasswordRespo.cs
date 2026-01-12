namespace UrbanStep.Application.Interface.Interface_ForgetPassword
{
    public interface IForgotPasswordRespo
    {
        // OTP
        Task SetOtpAsync(string email, string code, TimeSpan ttl, CancellationToken ct);
        Task InvalidateOtpAsync(string email, CancellationToken ct);
        Task<UseCaseDTO.Account_DTO.ForgetPasswordDTO.OtpVerifyResult> VerifyOtpAsync(string email, string code, CancellationToken ct);

        // Reset session token (opaque, server-side)
        Task<string> IssueResetSessionAsync(string email, TimeSpan ttl, CancellationToken ct);
        Task<bool> ValidateAndConsumeResetSessionAsync(string email, string token, CancellationToken ct);
    }
}

