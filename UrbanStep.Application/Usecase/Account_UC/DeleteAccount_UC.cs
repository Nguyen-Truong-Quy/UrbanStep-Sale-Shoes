using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Account_DTO.DeleteAccount;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Account_UC
{
    public sealed class DeleteAccount_UC
    {
        private readonly IRepository<Account, int> _repo;

        public DeleteAccount_UC(IRepository<Account, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteAccountOutputDTO input, CancellationToken ct = default)
        {
            if (input.IDAccount <= 0)
                throw new ArgumentException("IDAccount không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.IDAccount, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
