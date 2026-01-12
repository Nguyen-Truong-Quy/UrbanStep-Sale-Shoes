namespace UrbanStep.Application.UseCaseDTO.Account_DTO.EmailVerify_DTO
{
    public sealed class PendingVerifyRequest
    {
        public int AccountId { get; set; }
        public DateTime VerifyExpiresAtUtc { get; set; }
        public int SecondsLeft =>
            (int)Math.Max(0, (VerifyExpiresAtUtc - DateTime.UtcNow).TotalSeconds);
    }
}
