using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.Pattern.Strategies.VariantPricePattern;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class GetPriceByVariantId_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;
        private readonly IVariantPriceSelectionStrategy  _selector;

        public GetPriceByVariantId_UC(
            IRepository<VariantPrice, int> repo,
            IVariantPriceSelectionStrategy selector)
        {
            _repo = repo;
            _selector = selector;
        }

        public async Task<variantGetPriceByVariantID_Output?> HandleAsync(int variantId, CancellationToken ct = default)
        {
            if (variantId <= 0) throw new ArgumentException("variantID không hợp lệ.");

            var list = await _repo.Query(asNoTracking: true)
                .Where(x => x.VariantId == variantId)
                .ToListAsync(ct);

            var entity = _selector.SelectBest(list, DateTime.UtcNow);
            if (entity is null) return null;

            return new variantGetPriceByVariantID_Output(entity.Price, entity.DiscountPrice);
        }
    }
}
