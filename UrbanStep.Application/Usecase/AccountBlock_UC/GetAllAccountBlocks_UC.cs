using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.AccountBlock_UC
{
    public sealed class GetAllAccountBlocks_UC
    {
        private readonly IRepository<AccountBlock, int> _repo;

        public GetAllAccountBlocks_UC(IRepository<AccountBlock, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<AccountBlockOutputDTO>> HandleAsync(CancellationToken ct = default)
        {
            var list = await _repo.Query(asNoTracking: true)
                .OrderByDescending(x => x.BlockFromUtc)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
