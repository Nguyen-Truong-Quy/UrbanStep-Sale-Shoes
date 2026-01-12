using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class GetPriceByVariantId_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;

        public GetPriceByVariantId_UC(IRepository<VariantPrice, int> repo) => _repo = repo;

        public async Task<variantGetPriceByVariantID_Output?> HandleAsync(
            VariantGetPriceByVariantID_Input input,
            CancellationToken ct = default)
        {
            if (input.variantID <= 0) throw new ArgumentException("variantID không hợp lệ.");

            // Chọn giá "mới nhất" theo ValidFrom (null coi là nhỏ nhất)
            var entity = await _repo.Query(asNoTracking: true)
                .Where(x => x.VariantId == input.variantID)
                .OrderByDescending(x => x.ValidFrom ?? DateTime.MinValue)
                .ThenByDescending(x => x.Id)
                .FirstOrDefaultAsync(ct);

            if (entity is null) return null;

            return new variantGetPriceByVariantID_Output(entity.Price, entity.DiscountPrice);
        }
    }
}
