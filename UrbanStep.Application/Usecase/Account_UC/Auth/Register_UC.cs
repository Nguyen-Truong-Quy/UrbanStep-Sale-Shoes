using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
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
            // 1) Normalize
            var userName = input.UserName.Trim().ToLowerInvariant();
            var customerName = input.CustomerName.Trim();
            var birthDate = input.Date ?? DateTime.UtcNow;
            var now = DateTime.UtcNow;

            var passwordHash = Sha256(input.Password);

            //2) Check exist
            var exist = await _repoAccount.Query(asNoTracking: true)
                        .FirstOrDefaultAsync(x => x.username == userName, ct);

            if (exist != null)
                throw new ValidationException("Tài khoản đã tồn tại");


            //3) Hash Password
            var PasswordHash = Sha256(input.Password);


            //4) Mapper 

            var account = _accountFactory.Create(LoginMethodName.Local,userName, PasswordHash,2,null);


            var customer = Customer.create(
                 img: null,
                 name: customerName,                              
                 description: input.Description_User,
                 address: input.address ?? "",                 
                 sdt: input.phone,
                 date: birthDate,
                 idAccount: 0 
            ); 


            //5) Open transaction 
            await _unitOfWorkApplication.BeginTransactionAsync();
            try
            {

                //----------------------------------------------Logical DB
                await _repoAccount.AddAsync(account, ct);
                await _unitOfWorkApplication.SaveChangesAsync(ct);

                customer.IDAccount = account.IDAccount;

                await _repoCustomer.AddAsync(customer, ct);
                await _unitOfWorkApplication.SaveChangesAsync(ct);
                //------------------------------------------------------

                //Commit Trasaction
                await _unitOfWorkApplication.CommitAsync(ct);
            }
            catch(Exception ex)
            {
                //Roll back Trasaction
                await _unitOfWorkApplication.RollbackAsync(ct);
                throw;
            }

            return new RegisterOutputDTO(
              AccountID: account.IDAccount,
              CustomerName: customer.Name,                 
              address: customer.address,
              phone: customer.sdt,
              Description_User: customer.Description,
              Date: customer.Date
            );
        }   
            

        private static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
