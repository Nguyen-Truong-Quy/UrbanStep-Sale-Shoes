using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public sealed class UpdateVariantExistsValidationHandler : ProductVariantValidationHandlerBase<UpdateProductVariantValidationContext>
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;

        public UpdateVariantExistsValidationHandler(IRepository<ProductVariant, int> variantRepo)
        {
            _variantRepo = variantRepo;
        }

        protected override async Task ValidateAsync(UpdateProductVariantValidationContext context, CancellationToken ct)
        {
            context.Entity = await _variantRepo.GetByIdAsync(context.Input.Id, ct);
            if (context.Entity is null)
                throw new KeyNotFoundException($"Variant id={context.Input.Id} không tồn tại.");
        }
    }
}
