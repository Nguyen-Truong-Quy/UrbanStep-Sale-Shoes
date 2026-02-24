using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy
{
    public interface IPriceStrategySelector
    {
        IPriceStrategy Select(VariantPrice entity, DateTime utcNow);
    }
}
