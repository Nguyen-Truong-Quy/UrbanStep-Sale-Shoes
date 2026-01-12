using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantImage_UC
{
    public sealed class GetVariantImagesByVariantId_UC
    {
        private readonly IRepository<VariantImage, int> _repo;

        public GetVariantImagesByVariantId_UC(IRepository<VariantImage, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<VariantImageOutputDTO>> HandleAsync(int variantId, CancellationToken ct = default)
        {
            if (variantId <= 0) throw new ArgumentException("VariantId không hợp lệ.");

            var list = await _repo.Query(asNoTracking: true)
                .Where(x => x.VariantId == variantId)
                .OrderBy(x => x.SortOrder)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
