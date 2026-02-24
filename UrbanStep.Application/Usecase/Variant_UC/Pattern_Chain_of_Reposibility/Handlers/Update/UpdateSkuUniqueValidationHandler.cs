using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public sealed class UpdateSkuUniqueValidationHandler : ProductVariantValidationHandlerBase<UpdateProductVariantValidationContext>
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;

        public UpdateSkuUniqueValidationHandler(IRepository<ProductVariant, int> variantRepo)
        {
            _variantRepo = variantRepo;
        }

        protected override async Task ValidateAsync(UpdateProductVariantValidationContext context, CancellationToken ct)
        {
            var skuUsedByOther = await _variantRepo.AnyAsync(
                v => v.ProductId == context.Input.ProductId &&
                     v.SKU == context.NormalizedSku &&
                     v.Id != context.Input.Id,
                ct);

            if (skuUsedByOther)
                throw new InvalidOperationException("SKU đã tồn tại trong product này.");
        }
    }
}
