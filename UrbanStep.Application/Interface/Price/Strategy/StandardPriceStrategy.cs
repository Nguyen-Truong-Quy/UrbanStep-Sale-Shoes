using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy
{
    public class StandardPriceStrategy : IPriceStrategy
    {
        //Tình huống A: lấy giá gốc không có khuyến mãi
        public decimal GetBasePrice(VariantPrice entity)
        {
            return entity.Price;
        }
    }
    public class DiscountPriceStrategy : IPriceStrategy
    {
        //Tình huống B: lấy giá khuyến mãi
        public decimal GetBasePrice(VariantPrice entity)
        {
            var basePrice = entity.Price - entity.DiscountPrice;

            if (basePrice < 0)
            {
                return 0;
            }
            else 
                return basePrice;
        }
    }
}
