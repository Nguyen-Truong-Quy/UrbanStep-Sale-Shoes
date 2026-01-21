using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public sealed class ActiveNowSelectionStrategy : IVariantPriceSelectionStrategy
    {
        public VariantPrice? SelectBest(IEnumerable<VariantPrice> candidates, DateTime nowUtc)
        {
            var active = candidates.Where(x =>
                (x.ValidFrom == null || x.ValidFrom <= nowUtc) &&
                (x.ValidTo == null || x.ValidTo >= nowUtc));

            return active
                .OrderByDescending(x => x.ValidFrom ?? DateTime.MinValue)
                .ThenByDescending(x => x.Id)
                .FirstOrDefault();
        }
    }
}
