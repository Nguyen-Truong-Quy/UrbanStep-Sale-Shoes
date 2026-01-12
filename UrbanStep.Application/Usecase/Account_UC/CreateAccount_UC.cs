using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Account_UC
{
    public sealed class CreateAccount_UC
    {
        private readonly IRepository<Account, int> _repo;

        public CreateAccount_UC(IRepository<Account, int> repo)
        {
            _repo = repo;
        }

        public async Task<AccountOutputDTO> HandleAsync(AccountDTOInput input, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(input.Email))
                throw new ArgumentException("Email là bắt buộc.");
            if (string.IsNullOrWhiteSpace(input.Pass))
                throw new ArgumentException("Pass là bắt buộc.");
            if (input.IDRole <= 0)
                throw new ArgumentException("IDRole không hợp lệ.");

            // Chống trùng Email
            bool existed = await _repo.AnyAsync(x => x.Email == input.Email, ct);
            if (existed)
                throw new InvalidOperationException("Email đã tồn tại.");

            var entity = input.ToEntity(); // Account.Create(...) theo mapping :contentReference[oaicite:8]{index=8}

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
