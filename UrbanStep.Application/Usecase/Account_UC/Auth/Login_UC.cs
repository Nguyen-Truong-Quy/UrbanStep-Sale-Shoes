using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using UrbanStep.Application.Interface.Common; // Chứa IRepository
using UrbanStep.Application.Sercurity.JWT.Interface;
using UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.Token; // Chứa Entity RefreshToken

namespace UrbanStep.Application.Usecase.Account_UC.Auth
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
            var account = await _repoAccount.Query(asNoTracking: true)
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.username == input.userName, ct);
            

            if (account == null || account.Pass != Sha256(input.Password))
                throw new KeyNotFoundException("Tài khoản hoặc mật khẩu không chính xác.");


            //Create Access Token
            var jwt = _jwtGenerator.GenerateWithJti(account);


            //Hash TOken
            var rawRefresh = GenerateRefreshTokenString();


            var refreshHash = Sha256(rawRefresh);


            //Create Refresh Token
            var refreshEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                JwtId = jwt.Jti,
                Token = refreshHash,          // lưu hash
                CreationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                Used = false,
                Invalidated = false,
                AccountId = account.IDAccount
            };


            //Add Refresh Token to DB
            await _repoRefreshToken.AddAsync(refreshEntity, ct);
            await _repoRefreshToken.SaveChangesAsync(ct);


            //Return result
            return new LoginOutputDTO(
                jwt.AccessToken,
                rawRefresh,
                refreshEntity.ExpiryDate,
                account.IDAccount,
                account.username,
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


        private static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
