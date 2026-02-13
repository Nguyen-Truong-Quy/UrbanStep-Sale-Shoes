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
            //kiểm tra tồn tại account theo Email
            var account = await _repoAccount.Query()
            .Include(x => x.Role)
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Email == input.Email, ct);

            

            string avatarUrl = input.AvatarUrl;

            await _unitOfWork.BeginTransactionAsync(ct);
            try
            {
                if (account == null)
                {
                    account = _accountFactory.Create(
                      LoginMethodName.Google,
                        input.Email,
                        null, // Pass null
                        2, //enum ở đây là phương thức của google
                        input.GoogleId 
                     );

                    await _repoAccount.AddAsync(account);


                    await _unitOfWork.SaveChangesAsync(ct);


                    var accountid = account.IDAccount;


                    //Tạo Customer kèm Avatar từ Google
                    var newCustomer = Customer.create(
                        img: input.AvatarUrl,
                        name: input.FullName,
                        description: "Google Login",
                        address: "Đang cập nhật",
                        sdt: "02288",
                        date: DateTime.UtcNow,
                        idAccount: account.IDAccount
                        
                    );

                

                    await _repoCustomer.AddAsync(newCustomer, ct);

                    await _unitOfWork.SaveChangesAsync(ct);

                    await _unitOfWork.CommitAsync(ct);
                }
                else
                {
                    // Kiểm tra logic Block/Lock
                    if (account.IsLocked)
                    {
                        // Trường hợp 1: Có thời hạn khóa và thời hạn đó CHƯA trôi qua (Vẫn còn bị khóa)
                        if (account.LockedUntilUtc.HasValue && account.LockedUntilUtc.Value > DateTime.UtcNow)
                        {
                            var reason = account.LockReason ?? "Vi phạm chính sách";
                            var dateLocal = account.LockedUntilUtc.Value.ToLocalTime();
                            throw new InvalidOperationException($"Tài khoản bị khóa đến {dateLocal}. Lý do: {reason}");
                        }

                        // Trường hợp 2: Có thời hạn khóa nhưng thời hạn ĐÃ trôi qua -> Tự động mở khóa (Self-healing)
                        else if (account.LockedUntilUtc.HasValue && account.LockedUntilUtc.Value <= DateTime.UtcNow)
                        {
                            account.IsLocked = false;
                            account.LockedUntilUtc = null;
                            account.LockReason = null;

                            // Không cần gọi SaveChanges ngay lập tức ở đây 
                            // vì cuối hàm bạn đã có _unitOfWork.SaveChangesAsync(ct);
                        }

                        // Trường hợp 3: IsLocked = true nhưng LockedUntilUtc = null (Khóa vĩnh viễn)
                        else
                        {
                            var reason = account.LockReason ?? "Vi phạm nghiêm trọng";
                            throw new InvalidOperationException($"Tài khoản bị khóa vĩnh viễn. Lý do: {reason}");
                        }
                    }
                }
            }
            catch(Exception)
            {
                _unitOfWork.RollbackAsync();
            };
            

            var jwt = _jwtGenerator.GenerateWithJti(account);

            //Tạo Refresh Token
            var rawRefresh = GenerateRefreshTokenString();

            var refreshHash = Sha256(rawRefresh);

            //lưu thông tin vào bảng RefreshToken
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

            //lưu toàn bộ vào db
            await _unitOfWork.SaveChangesAsync(ct);

            return new LoginOutputDTO(
                AccessToken: jwt.AccessToken,
                RefreshTokenRaw: rawRefresh,
                RefreshExpiresAt: refreshEntity.ExpiryDate,
                AccountId: account.IDAccount,
                Email: account.Email,
                RoleName: account.Role?.TenRole ?? "Customer",
                Avatar: avatarUrl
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