using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.DeleteAccountBlock;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.AccountBlock_UC
{
    public sealed class DeleteAccountBlock_UC
    {
        private readonly IRepository<AccountBlock, int> _repo;

        public DeleteAccountBlock_UC(IRepository<AccountBlock, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteAccountBlockInput_DTO input, CancellationToken ct = default)
        {
            if (input.BlockId <= 0) throw new ArgumentException("BlockId không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.BlockId, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
