using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Account_DTO.RegisterDTO;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.EAccount.Interface.Factory;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Usecase.Account_UC.Auth
{
    public class Register_UC
    {
        private readonly IRepository<Account, int> _repoAccount;

        private readonly IRepository<Customer, int> _repoCustomer;

        private readonly IRepository<Role, int> _repoRole;

        private readonly IUnitOfWorkApplication _unitOfWorkApplication;

        private readonly AccountFactory _accountFactory;

        public Register_UC(
            IRepository<Account, int> repoAccount, 
            IRepository<Customer, int> repoCustomer,
            IRepository<Role, int> repoRole, 
            IUnitOfWorkApplication unitOfWorkApplication,
            AccountFactory accountFactory)
        {
            _repoAccount = repoAccount;
            _repoCustomer = repoCustomer;
            _repoRole = repoRole;
            _unitOfWorkApplication = unitOfWorkApplication;
            _accountFactory = accountFactory;
        }

        public async Task<RegisterOutputDTO> HandleAsync(RegisterRequestDTO input, CancellationToken ct)
        {
            //Variable
            Account account;

            // 1) Normalize
            var email = (input.Email ?? "").Trim().ToLowerInvariant();

            var userName = input.UserName.Trim().ToLowerInvariant();

            var customerName = input.CustomerName.Trim();

            var birthDate = input.Date ?? DateTime.UtcNow;

            var now = DateTime.UtcNow;

            //2) Check exist
            var exist = await _repoAccount.Query(asNoTracking: true)
                        .FirstOrDefaultAsync(x => x.username == userName, ct);

            if (exist != null)
                throw new ValidationException("Tài khoản đã tồn tại");

            var existByEmail = await _repoAccount.Query()
                            .FirstOrDefaultAsync(x => x.Email == email, ct);

            //3) Hash Password
            var PasswordHash = BCrypt.Net.BCrypt.HashPassword(input.Password);


            // tìm theo email để link google 

            if (!string.IsNullOrWhiteSpace(email))
            {
                existByEmail = await _repoAccount.Query()
                    .FirstOrDefaultAsync(x => x.Email == email, ct);
            }

            //4) Open transaction 
            await _unitOfWorkApplication.BeginTransactionAsync();
            try
            {

                if (existByEmail == null)
                {
                    // tạo mới local
                    account = _accountFactory.Create(LoginMethodName.Local, userName, email, PasswordHash, 2, null);
                    await _repoAccount.AddAsync(account, ct);
                    await _unitOfWorkApplication.SaveChangesAsync(ct);
                }


                else
                {
                    // email đã tồn tại (google-only hoặc linked)
                    if (!string.IsNullOrEmpty(existByEmail.Pass))
                        throw new ValidationException("Email đã được đăng ký.");

                    // google-only -> set password (link local)
                    existByEmail.username ??= userName;
                    existByEmail.Pass = PasswordHash;
                    existByEmail.AuthProvider = LoginMethodName.LocalandGoogle;


                    _repoAccount.Update(existByEmail);

                    await _unitOfWorkApplication.SaveChangesAsync(ct);

                    account = existByEmail;
                }

                // tạo customer 
                var customer = await _repoCustomer.Query()
                    .FirstOrDefaultAsync(c => c.IDAccount == account.IDAccount, ct);

                if (customer == null)
                {
                    customer = Customer.create(
                        img: null,
                        name: customerName,
                        description: input.Description_User,
                        address: input.address ?? "",
                        sdt: input.phone,
                        date: birthDate,
                        idAccount: account.IDAccount
                    );

                    await _repoCustomer.AddAsync(customer, ct);
                     
                    await _unitOfWorkApplication.SaveChangesAsync(ct);
                }

                await _unitOfWorkApplication.CommitAsync(ct);

                return new RegisterOutputDTO(
                   AccountID: account.IDAccount,
                   CustomerName: customer.Name,
                   address: customer.address,
                   phone: customer.sdt,
                   Description_User: customer.Description,
                   Date: customer.Date
                );
            }
            catch (Exception ex) {

                await _unitOfWorkApplication.RollbackAsync(ct);

                throw;
            }
        }   
    }
}
