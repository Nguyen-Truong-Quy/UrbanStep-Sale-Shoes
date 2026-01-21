using UrbanStep.Application.Usecase.VariantPrice_UC;

namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public sealed class DefaultVariantPriceValidationStrategy : IVariantPriceValidationStrategy
    {
        public void ValidateCurrency(string currency) => VariantPriceGuards.ValidateCurrency(currency);
        public void ValidateMoney(decimal price, decimal discountPrice) => VariantPriceGuards.ValidateMoney(price, discountPrice);
        public void ValidateRange(DateTime? validFrom, DateTime? validTo) => VariantPriceGuards.ValidateRange(validFrom, validTo);
    }
}
