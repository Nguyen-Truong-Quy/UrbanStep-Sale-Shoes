namespace UrbanStep.Application.UseCaseDTO.Account_DTO.EmailVerify_DTO
{
    public sealed record VerifyEmailRequest(int AccountId, string RawKey);
}
