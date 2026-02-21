using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.Sercurity.JWT.Interface;
using UrbanStep.Application.Services.Facebook.Interfaces;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Facebook_Login;
using UrbanStep.Application.UseCaseDTO.Account_DTO.Google_Login;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.EAccount.Interface.Factory;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.Token;

namespace UrbanStep.Application.Usecase.Account_UC.Auth
{
    public sealed class FacebookLogin_UC
    {
        private readonly IRepository<Account, int> _repoAccount;
        private readonly IRepository<RefreshToken, Guid> _repoRefreshToken;
        private readonly IRepository<Customer, int> _repoCustomer;
        private readonly IJwtTokenGenerator _jwtGenerator;
        private readonly IUnitOfWorkApplication _unitOfWork;
        private readonly IFacebookAuthService _facebookService;
        private readonly AccountFactory _accountFactory;

        public FacebookLogin_UC(
            IRepository<Account, int> repoAccount,
            IRepository<RefreshToken, Guid> repoRefreshToken,
            IRepository<Customer, int> repoCustomer,
            IJwtTokenGenerator jwtGenerator,
            IUnitOfWorkApplication unitOfWork,
            IFacebookAuthService facebookService,
            AccountFactory accountFactory)
        {
            _repoAccount = repoAccount;
            _repoRefreshToken = repoRefreshToken;
            _repoCustomer = repoCustomer;
            _jwtGenerator = jwtGenerator;
            _unitOfWork = unitOfWork;
            _facebookService = facebookService;
            _accountFactory = accountFactory;
        }

        public async Task<LoginOutputDTO> HandleAsync(FacebookLoginInputDTO input, CancellationToken ct)
        {
            var fbInfo = await _facebookService.GetUserInfoAsync(input.AccessToken);

            var account = await _repoAccount.Query()
              .Include(x => x.Role)
              .Include(x => x.Customer)
              .FirstOrDefaultAsync(x => x.FacebookId == fbInfo.FacebookId || x.Email == fbInfo.Email, ct);

            // 1. Bắt đầu Transaction
            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                if (account == null)
                {
                    // --- TẠO MỚI ---
                    string emailToSave = fbInfo.Email;

                    // Logic Email giả (Chuẩn rồi)
                    if (string.IsNullOrEmpty(emailToSave))
                    {
                        emailToSave = $"{fbInfo.FacebookId}@temp.urbanstep";
                    }

                    account = _accountFactory.Create(
                        LoginMethodName.Facebook,
                        "abc_fb",
                        emailToSave,
                        null,
                        2,
                        fbInfo.FacebookId
                    );

                    await _repoAccount.AddAsync(account, ct);
                    await _unitOfWork.SaveChangesAsync(ct); // Lưu tạm để lấy IDAccount

                    var newCustomer = Customer.create(
                        img: fbInfo.AvatarUrl,
                        name: $"{fbInfo.FirstName} {fbInfo.LastName}",
                        description: "Facebook Login",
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
                    if (account.IsLocked)
                    {
                        if (account.LockedUntilUtc.HasValue && account.LockedUntilUtc.Value > DateTime.UtcNow)
                            throw new InvalidOperationException("Tài khoản đang bị khóa.");
                    }

                    if (string.IsNullOrEmpty(account.FacebookId))
                    {
                        account.FacebookId = fbInfo.FacebookId;
                        await _unitOfWork.SaveChangesAsync(ct);
                    }
                }

                // 3. Tạo Token (Đưa vào trong khối Try luôn để an toàn)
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
                    Avatar: account.Customer?.IMG ?? fbInfo.AvatarUrl
                );
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync(ct);
                var realError = ex.InnerException?.Message ?? ex.Message;
                throw new Exception("Lỗi xử lý Login: " + realError);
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