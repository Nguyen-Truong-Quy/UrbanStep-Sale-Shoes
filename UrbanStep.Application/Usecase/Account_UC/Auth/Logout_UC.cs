using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.Token;

namespace UrbanStep.Application.Usecase.Account_UC.Auth
{
    public sealed class Logout_UC
    {
        private readonly IRepository<RefreshToken, Guid> _repoRefreshToken;

        public Logout_UC(IRepository<RefreshToken, Guid> repoRefreshToken)
        {
            _repoRefreshToken = repoRefreshToken;
        }

        public async Task HandleAsync(string rawRefreshToken, CancellationToken ct)
        {
            var hash = Sha256(rawRefreshToken);
            var tokenEntity = await _repoRefreshToken.Query()
                .FirstOrDefaultAsync(x => x.Token == hash, ct);

            if (tokenEntity != null)
            {
                tokenEntity.Invalidated = true; // Đánh dấu token đã hủy
                await _repoRefreshToken.SaveChangesAsync(ct);
            }
        }

        private static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
