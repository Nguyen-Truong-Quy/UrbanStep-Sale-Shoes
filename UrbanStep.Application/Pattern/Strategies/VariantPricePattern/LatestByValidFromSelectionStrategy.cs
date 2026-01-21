using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public sealed class LatestByValidFromSelectionStrategy : IVariantPriceSelectionStrategy
    {
        public VariantPrice? SelectBest(IEnumerable<VariantPrice> candidates, DateTime nowUtc)
            => candidates
                .OrderByDescending(x => x.ValidFrom ?? DateTime.MinValue)
                .ThenByDescending(x => x.Id)
                .FirstOrDefault();
    }
}
