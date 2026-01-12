namespace UrbanStep.Application.UseCaseDTO.Account_DTO.ForgetPasswordDTO
{
    public enum OtpVerifyResult
    {
        Ok,
        NotFound,
        Expired,
        TooManyAttempts,
        Mismatch
    }

    public sealed record OtpEntry(string Hash, DateTimeOffset Exp, int Attempts, int MaxAttempts);
}
