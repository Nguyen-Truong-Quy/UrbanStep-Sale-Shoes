using UrbanStep.Domain.Entity.EVariant;
using System;
namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public interface IVariantPriceSelectionStrategy
    {
        VariantPrice? SelectBest(IEnumerable<VariantPrice> candidates, DateTime nowUtc);
    }
}
