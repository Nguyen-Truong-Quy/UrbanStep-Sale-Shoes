using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalType_UC
{
    public sealed class GetAllOptionalTypes_UC
    {
        private readonly IRepository<OptionType, int> _repo;

        public GetAllOptionalTypes_UC(IRepository<OptionType, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<OptionalTypeOutput>> HandleAsync(CancellationToken ct = default)
        {
            var list = await _repo.Query(asNoTracking: true)
                .OrderBy(x => x.Id)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
