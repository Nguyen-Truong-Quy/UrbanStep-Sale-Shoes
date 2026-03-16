using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy.Interface
{
    public interface IPriceStrategy
    {
        decimal GetBasePrice(VariantPrice entity);

    }
}
