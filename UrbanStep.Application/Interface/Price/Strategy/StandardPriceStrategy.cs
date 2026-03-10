using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Price.Strategy
{
    public class StandardPriceStrategy : IPriceStrategy
    {
        // Tinh huong A: lay gia niem yet, khong ap dung khuyen mai.
        public decimal GetBasePrice(VariantPrice entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            return entity.Price < 0m ? 0m : entity.Price;
        }
    }

    public class DiscountPriceStrategy : IPriceStrategy
    {
        // Tinh huong B: lay gia sau khi tru DiscountPrice.
        public decimal GetBasePrice(VariantPrice entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));

            var basePrice = entity.Price - entity.DiscountPrice;
            return basePrice < 0m ? 0m : basePrice;
        }
    }
}
