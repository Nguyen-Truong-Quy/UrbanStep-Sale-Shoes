using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getAllPrice_ByVariantId;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC.Querry
{
    public sealed class GetAllPriceByVariantId_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;

        public GetAllPriceByVariantId_UC(IRepository<VariantPrice, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<VariantPriceOutputDTO>> HandleAsync(getAll_VariantPrice_ByVariantId input, CancellationToken ct = default)
        {
            // 1. Validate Input
            if (input.VariantId <= 0)
                throw new ArgumentException("Vui lòng cung cấp variantId hợp lệ.");

            // 2. Query Database
            var list = await _repo.Query(asNoTracking: true)
                .Where(x => x.VariantId == input.VariantId)
                .OrderByDescending(x => x.ValidFrom ?? DateTime.MinValue)
                .Select(x => x.ToResult()) 
                .ToListAsync(ct);

            return list;
        }
    }
}
