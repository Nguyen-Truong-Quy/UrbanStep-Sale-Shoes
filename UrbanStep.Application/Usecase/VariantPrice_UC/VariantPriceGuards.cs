namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    internal static class VariantPriceGuards
    {
        public static void ValidateCurrency(string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency là bắt buộc.");
        }

        public static void ValidateMoney(decimal price, decimal discount)
        {
            if (price < 0) throw new ArgumentException("Price không được âm.");
            if (discount < 0) throw new ArgumentException("DiscountPrice không được âm.");
            if (discount > price) throw new ArgumentException("DiscountPrice không được lớn hơn Price.");
        }

        public static void ValidateRange(DateTime? from, DateTime? to)
        {
            if (from.HasValue && to.HasValue && from.Value >= to.Value)
                throw new ArgumentException("ValidFrom phải nhỏ hơn ValidTo.");
        }
    }
}
