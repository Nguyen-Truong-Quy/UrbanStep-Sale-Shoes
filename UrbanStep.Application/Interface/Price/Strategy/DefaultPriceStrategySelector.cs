using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy
{
    public sealed class DefaultPriceStrategySelector : IPriceStrategySelector
    {
        private static readonly IPriceStrategy StandardStrategy = new StandardPriceStrategy();
        private static readonly IPriceStrategy DiscountStrategy = new DiscountPriceStrategy();

        public IPriceStrategy Select(VariantPrice entity, DateTime utcNow)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));

            return ShouldUseDiscountPrice(entity, utcNow)
                ? DiscountStrategy
                : StandardStrategy;
        }

        private static bool ShouldUseDiscountPrice(VariantPrice entity, DateTime utcNow)
        {
            if (entity.Status != PriceStatus.Active) return false;
            if (entity.DiscountPrice <= 0m) return false;

            var validFrom = entity.ValidFrom ?? DateTime.MinValue;
            var validTo = entity.ValidTo ?? DateTime.MaxValue;

            return utcNow >= validFrom && utcNow <= validTo;
        }
    }
}
