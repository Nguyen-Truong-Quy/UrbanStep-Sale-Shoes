using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public sealed class UpdateLatestByValidFromStrategy : IVariantPriceUpdateTargetStrategy
    {
        public Task<VariantPrice?> FindTargetAsync(
            IRepository<VariantPrice, int> repo,
            int variantId,
            string currency,
            CancellationToken ct)
        {
            return repo.Query(asNoTracking: false)
                .Where(p => p.VariantId == variantId && p.Currency == currency)
                .OrderByDescending(p => p.ValidFrom ?? DateTime.MinValue)
                .ThenByDescending(p => p.Id)
                .FirstOrDefaultAsync(ct);
        }
    }
}
