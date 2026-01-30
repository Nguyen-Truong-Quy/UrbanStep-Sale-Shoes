    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Application.Interface.Price.Decorator;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy.Caculate
{
    public class StrategyBasedPriceCalculator : IPriceCalculator
    {
        private readonly IPriceStrategy _price;
        private readonly VariantPrice _entity;
        public StrategyBasedPriceCalculator(IPriceStrategy priceStrategy, VariantPrice variantPrice)
        {
            _price = priceStrategy;
            _entity = variantPrice;
        }
        public decimal CalculatePrice()
        {
            return _price.GetBasePrice(_entity);
        }   
    }
}
