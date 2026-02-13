using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Account_UC.CRUD
{
    public sealed class GetAllAccounts_UC
    {
        private readonly IRepository<Account, int> _repo;

        public GetAllAccounts_UC(IRepository<Account, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<AccountOutputDTO>> HandleAsync(CancellationToken ct = default)
        {
            var list = await _repo.Query(asNoTracking: true)
                .Include(x => x.Role)
                .OrderBy(x => x.IDAccount)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
