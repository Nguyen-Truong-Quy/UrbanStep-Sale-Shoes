using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Application.UseCaseDTO.Account_DTO.UpdateAccount;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Account_UC
{
    public sealed class UpdateAccount_UC
    {
        private readonly IRepository<Account, int> _repo;

        public UpdateAccount_UC(IRepository<Account, int> repo)
        {
            _repo = repo;
        }

        public async Task<AccountOutputDTO> HandleAsync(int id, UpdateAccountDTO input, CancellationToken ct = default)
        {
            if (id <= 0) throw new ArgumentException("IDAccount không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.Email)) throw new ArgumentException("Email là bắt buộc.");
            if (string.IsNullOrWhiteSpace(input.Pass)) throw new ArgumentException("Pass là bắt buộc.");
            if (input.IDRole <= 0) throw new ArgumentException("IDRole không hợp lệ.");

            var entity = await _repo.Query(asNoTracking: false)
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.IDAccount == id, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Account với IDAccount = {id}");

            // Chống trùng Email (trừ chính nó)
            bool existedEmail = await _repo.AnyAsync(x => x.IDAccount != id && x.Email == input.Email, ct);
            if (existedEmail)
                throw new InvalidOperationException("Email đã tồn tại.");

            entity.ApplyUpdate(input); // mapping :contentReference[oaicite:11]{index=11}

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            // reload Role name nếu cần (tuỳ EF tracking)
            return entity.ToResult();
        }
    }
}
