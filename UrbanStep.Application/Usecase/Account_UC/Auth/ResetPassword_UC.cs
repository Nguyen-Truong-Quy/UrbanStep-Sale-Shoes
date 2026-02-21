using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.Interface.Email;
using UrbanStep.Application.UseCaseDTO.EmailDTO;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.EOTP;

namespace UrbanStep.Application.Usecase.Account_UC.Auth
{
    public class ResetPassword_UC : IResetPasswordUseCase
    {
        private readonly IRepository<OtpToken, long> _otpRepo;

        private readonly OtpSettings _opt;

        private readonly IRepository<Account, int> _userRepo;

        private readonly IUnitOfWorkApplication unitOfWorkApplication;

        private readonly IOtpService _otpService;

        public ResetPassword_UC(IRepository<OtpToken, long> otpRepo,
            IOptions<OtpSettings> opt,
            IRepository<Account, int> userRepo,
            IUnitOfWorkApplication unitOfWorkApplication,
            IOtpService otpService)
        {
            _otpRepo = otpRepo;
            _opt = opt.Value;
            _userRepo = userRepo;
            this.unitOfWorkApplication = unitOfWorkApplication;
            _otpService = otpService;
        }

        public async Task ResetAsync(string email, string otp, string newPassword, CancellationToken ct = default)
        {
            email = email.Trim().ToLowerInvariant();

            // 1) tìm otp record đã verify
            var token = await _otpRepo.Query().FirstOrDefaultAsync(x =>
                x.Email == email &&
                x.Purpose == OtpPurpose.ForgotPassword &&
                x.UsedAtUtc != null, ct);


            if (token == null) throw new Exception("Không hợp lệ.");

            // 2) validate password (min length, complexity)
            if (newPassword.Length < 8) throw new Exception("Mật khẩu tối thiểu 8 ký tự.");

            // 3) update password của user
            var user = await _userRepo.Query().FirstOrDefaultAsync(u => u.Email == email, ct);

            if (user == null) throw new Exception("Tài khoản không tồn tại.");

            //Hash Pasword
            user.Pass = BCrypt.Net.BCrypt.HashPassword(newPassword);

            // invalidate token (dùng 1 lần)
            token.ResetTokenExpiredAtUtc = DateTime.UtcNow;

            await unitOfWorkApplication.BeginTransactionAsync(ct);

            try
            {
                _userRepo.Update(user);
                _otpRepo.Update(token);

                await unitOfWorkApplication.SaveChangesAsync(ct);

                await unitOfWorkApplication.CommitAsync(ct);
            }
            catch
            {
                await unitOfWorkApplication.RollbackAsync(ct);
                throw;
            }
        }
    }
}
