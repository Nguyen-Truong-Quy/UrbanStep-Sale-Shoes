using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.AccountBlock_UC
{
    public sealed class GetAccountBlocksByAccountId_UC
    {
        private readonly IRepository<AccountBlock, int> _repo;

        public GetAccountBlocksByAccountId_UC(IRepository<AccountBlock, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<AccountBlockOutputDTO>> HandleAsync(int accountId, CancellationToken ct = default)
        {
            if (accountId <= 0) throw new ArgumentException("accountId không hợp lệ.");

            var list = await _repo.Query(asNoTracking: true)
                .Where(x => x.IDAccount == accountId)
                .OrderByDescending(x => x.BlockFromUtc)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
