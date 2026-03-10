using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public sealed class CreateSkuUniqueValidationHandler : ProductVariantValidationHandlerBase<CreateProductVariantValidationContext>
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;

        public CreateSkuUniqueValidationHandler(IRepository<ProductVariant, int> variantRepo)
        {
            _variantRepo = variantRepo;
        }

        protected override async Task ValidateAsync(CreateProductVariantValidationContext context, CancellationToken ct)
        {
            var skuExists = await _variantRepo.AnyAsync(
                v => v.ProductId == context.Input.ProductId && v.SKU == context.NormalizedSku,
                ct);

            if (skuExists)
                throw new InvalidOperationException("SKU đã tồn tại trong product này.");
        }
    }
}
