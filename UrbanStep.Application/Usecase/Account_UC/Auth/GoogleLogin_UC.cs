using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.Sercurity.JWT.Interface;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Google_Login;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.EAccount.Interface.Factory;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.Token;

namespace UrbanStep.Application.Usecase.Account_UC.Auth
{
    public sealed class GoogleLogin_UC
    {
        private readonly IRepository<Account, int> _repoAccount;
        private readonly IRepository<RefreshToken, Guid> _repoRefreshToken;
        private readonly IRepository<Customer, int> _repoCustomer;
        private readonly IJwtTokenGenerator _jwtGenerator;
        private readonly AccountFactory _accountFactory;
        //unit of work
        private readonly IUnitOfWorkApplication _unitOfWork;

        public GoogleLogin_UC(
            IRepository<Account, int> repoAccount,
            IRepository<RefreshToken, Guid> repoRefreshToken,
            IRepository<Customer, int> repoCustomer,
            IJwtTokenGenerator jwtGenerator,
            IUnitOfWorkApplication unitOfWork,
            AccountFactory accountFactory
            )
        {
            _repoAccount = repoAccount;
            _repoRefreshToken = repoRefreshToken;
            _repoCustomer = repoCustomer;
            _jwtGenerator = jwtGenerator;
            _unitOfWork = unitOfWork;
            _accountFactory = accountFactory;
        }

        public async Task<LoginOutputDTO> HandleAsync(GoogleLoginInputDTO input, CancellationToken ct)
        {
            var email = input.Email.Trim().ToLowerInvariant();

            await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                var account = await _repoAccount.Query()
                    .Include(x => x.Role)
                    .Include(x => x.Customer)
                    .FirstOrDefaultAsync(x => x.Email == email, ct);

                if (account == null)
                {
                    account = _accountFactory.Create(
                        LoginMethodName.Google,
                        email,
                        null,
                        "abc_google",
                        2,
                        input.GoogleId
                    );

                    await _repoAccount.AddAsync(account, ct);

                    await _unitOfWork.SaveChangesAsync(ct);

                    var newCustomer = Customer.create(
                        img: input.AvatarUrl,
                        name: input.FullName,
                        description: "Google Login",
                        address: "Đang cập nhật",
                        sdt: "",
                        date: DateTime.UtcNow,
                        idAccount: account.IDAccount
                    );

                    await _repoCustomer.AddAsync(newCustomer, ct);

                    await _unitOfWork.SaveChangesAsync(ct);
                }
                else
                {
                    // lock check 
                    if (account.IsLocked)
                    {
                        if (account.LockedUntilUtc.HasValue && account.LockedUntilUtc.Value > DateTime.UtcNow)
                            throw new InvalidOperationException("Tài khoản đang bị khóa.");
                    }


                    // Link GoogleId nếu chưa có (Có thể đăng kí bằng Local sau đó link)
                    if (string.IsNullOrEmpty(account.GoogleId))
                    {
                        account.GoogleId = input.GoogleId;
                        await _unitOfWork.SaveChangesAsync(ct);
                    }
                }

                var jwt = _jwtGenerator.GenerateWithJti(account);
                var rawRefresh = GenerateRefreshTokenString();
                var refreshHash = Sha256(rawRefresh);

                var refreshEntity = new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    JwtId = jwt.Jti,
                    Token = refreshHash,
                    CreationDate = DateTime.UtcNow,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    Used = false,
                    Invalidated = false,
                    AccountId = account.IDAccount
                };

                await _repoRefreshToken.AddAsync(refreshEntity, ct);

                await _unitOfWork.SaveChangesAsync(ct);

                await _unitOfWork.CommitAsync(ct);

                return new LoginOutputDTO(
                    AccessToken: jwt.AccessToken,
                    RefreshTokenRaw: rawRefresh,
                    RefreshExpiresAt: refreshEntity.ExpiryDate,
                    AccountId: account.IDAccount,
                    Email: account.Email,
                    RoleName: account.Role?.TenRole ?? "Customer",
                    Avatar: input.AvatarUrl
                );
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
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