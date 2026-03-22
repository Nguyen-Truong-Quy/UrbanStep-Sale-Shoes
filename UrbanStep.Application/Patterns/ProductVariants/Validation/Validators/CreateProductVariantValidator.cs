using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Patterns.ProductVariants.Validation
{
    public sealed class CreateProductVariantValidator : ICreateProductVariantValidator
    {
        private readonly IRepository<Product, long> _productRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;

        public CreateProductVariantValidator(
            IRepository<Product, long> productRepo,
            IRepository<ProductVariant, int> variantRepo)
        {
            _productRepo = productRepo;
            _variantRepo = variantRepo;
        }

        public async Task ValidateAsync(CreateProductVariantValidationContext context, CancellationToken ct = default)
        {
            if (context.Input.ProductId <= 0)
                throw new ArgumentException("Invalid ProductId.");  

            if (string.IsNullOrWhiteSpace(context.Input.SKU))
                throw new ArgumentException("SKU is required.");

            if (string.IsNullOrWhiteSpace(context.Input.VariantName))
                throw new ArgumentException("VariantName is required.");

            if (context.Input.Quantity < 0)
                throw new ArgumentException("Quantity must be greater than or equal to 0.");

            context.NormalizedSku = context.Input.SKU.Trim();
            context.NormalizedVariantName = context.Input.VariantName.Trim();

            var productExists = await _productRepo.AnyAsync(p => p.ProductID == context.Input.ProductId, ct);
            if (!productExists)
                throw new KeyNotFoundException($"ProductId={context.Input.ProductId} not found.");

            var skuExists = await _variantRepo.AnyAsync(
                v => v.ProductId == context.Input.ProductId && v.SKU == context.NormalizedSku,
                ct);

            if (skuExists)
                throw new InvalidOperationException("SKU already exists in this product.");
        }
    }
}
