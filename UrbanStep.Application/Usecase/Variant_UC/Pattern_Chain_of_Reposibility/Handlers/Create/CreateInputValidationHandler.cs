namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public sealed class CreateInputValidationHandler : ProductVariantValidationHandlerBase<CreateProductVariantValidationContext>
    {
        protected override Task ValidateAsync(CreateProductVariantValidationContext context, CancellationToken ct)
        {
            if (context.Input.ProductId <= 0)
                throw new ArgumentException("ProductId không hợp lệ.");

            if (string.IsNullOrWhiteSpace(context.Input.SKU))
                throw new ArgumentException("SKU là bắt buộc.");

            if (string.IsNullOrWhiteSpace(context.Input.VariantName))
                throw new ArgumentException("VariantName là bắt buộc.");

            if (context.Input.Quantity < 0)
                throw new ArgumentException("Quantity không được âm.");

            context.NormalizedSku = context.Input.SKU.Trim();
            context.NormalizedVariantName = context.Input.VariantName.Trim();
            return Task.CompletedTask;
        }
    }
}
