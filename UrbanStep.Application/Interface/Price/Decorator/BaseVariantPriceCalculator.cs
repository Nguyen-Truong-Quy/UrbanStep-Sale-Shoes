using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Decorator
{
    public class BaseVariantPriceCalculator : IPriceCalculator
    {
        private readonly VariantPrice _entity;

        public BaseVariantPriceCalculator(VariantPrice entity)
        {
            _entity = entity;
        }

        public decimal CalculatePrice()
        {
            // Giá gốc = Giá niêm yết - Giảm giá cứng trong DB
            var basePrice = _entity.Price - _entity.DiscountPrice;
            return basePrice < 0 ? 0 : basePrice;
        }
    }
}
