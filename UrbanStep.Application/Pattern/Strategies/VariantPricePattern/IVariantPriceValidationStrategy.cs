namespace UrbanStep.Application.Pattern.Strategies.VariantPricePattern
{
    public interface IVariantPriceValidationStrategy
    {
        void ValidateCurrency(string currency);
        void ValidateMoney(decimal price, decimal discountPrice);
        void ValidateRange(DateTime? validFrom, DateTime? validTo);
    }
}
