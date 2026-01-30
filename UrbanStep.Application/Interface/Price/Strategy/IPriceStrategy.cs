using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy
{
    public interface IPriceStrategy
    {
        decimal GetBasePrice(VariantPrice entity);

    }
}
