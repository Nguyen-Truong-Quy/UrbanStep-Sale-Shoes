using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Interface.Interface_Email_Respository
{
    public interface IEmailVerifyKeyRepository
    {
        Task AddAsync(EmailVerifyKey key, CancellationToken ct);
        Task<EmailVerifyKey?> FindAsync(int accountId, string keyHash, CancellationToken ct);
        Task UpdateAsync(EmailVerifyKey key, CancellationToken ct);

        Task CleanUpExpiredKeys(int accountId, CancellationToken ct);

        Task<List<EmailVerifyKey>> GetKeysByAccountId(int accountId, CancellationToken ct);
    }
}
