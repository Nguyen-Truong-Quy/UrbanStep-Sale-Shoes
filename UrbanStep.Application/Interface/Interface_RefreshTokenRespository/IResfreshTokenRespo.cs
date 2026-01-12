using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.ERefreshToken;

namespace UrbanStep.Application.Interface.Interface_RefreshTokenRespository
{
    public interface IResfreshTokenRespo
    {
        Task<RefreshToken> IssueAsync(Account account, CancellationToken ct = default);
        Task<RefreshToken?> GetActiveAsync(string token, CancellationToken ct = default);
        Task RevokeAsync(string token, CancellationToken ct = default);
    }
}
