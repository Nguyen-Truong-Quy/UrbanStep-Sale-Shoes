using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using UrbanStep.Application.Interface.Authentication;
using UrbanStep.Application.Interface.Common; // Chứa IRepository
using UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.Token; // Chứa Entity RefreshToken

namespace UrbanStep.Application.Usecase.Account_UC
{
    public sealed class Login_UC
    {
        private readonly IRepository<Account, int> _repoAccount;

        // 1. Thay AppDbContext bằng Repository của RefreshToken
        // Vì Id của RefreshToken là Guid nên ta dùng IRepository<RefreshToken, Guid>
        private readonly IRepository<RefreshToken, Guid> _repoRefreshToken;

        private readonly IJwtTokenGenerator _jwtGenerator;

        public Login_UC(
            IRepository<Account, int> repoAccount,
            IRepository<RefreshToken, Guid> repoRefreshToken, // <--- Inject vào đây
            IJwtTokenGenerator jwtGenerator)
        {
            _repoAccount = repoAccount;
            _repoRefreshToken = repoRefreshToken;
            _jwtGenerator = jwtGenerator;
        }

        public async Task<LoginOutputDTO> HandleAsync(LoginInputDTO input, CancellationToken ct)
        {
            // --- Logic kiểm tra đăng nhập (Giữ nguyên) ---
            var account = await _repoAccount.Query(asNoTracking: true)
                                     .Include(x => x.Role)
                                     .FirstOrDefaultAsync(x => x.Email == input.Email, ct);

            if (account == null || account.Pass != input.Password)
            {
                throw new KeyNotFoundException("Tài khoản hoặc mật khẩu không chính xác.");
            }

            // --- Logic tạo Access Token (Giữ nguyên) ---
            string accessToken = _jwtGenerator.GenerateToken(account);

            // --- Logic tạo và lưu Refresh Token (ĐÃ SỬA) ---

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                JwtId = Guid.NewGuid().ToString(),
                Token = GenerateRefreshTokenString(),
                CreationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                Used = false,
                Invalidated = false,
                AccountId = account.IDAccount
            };

            // 2. Sử dụng Repository để thêm và lưu
            await _repoRefreshToken.AddAsync(refreshTokenEntity, ct);

            // 3. Quan trọng: Gọi SaveChangesAsync từ Repository để đẩy dữ liệu xuống DB
            await _repoRefreshToken.SaveChangesAsync(ct);

            return new LoginOutputDTO(
                accessToken,
                refreshTokenEntity.Token,
                account.IDAccount,
                account.Email,
                account.Role?.TenRole ?? "Customer"
            );
        }

        private string GenerateRefreshTokenString()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}