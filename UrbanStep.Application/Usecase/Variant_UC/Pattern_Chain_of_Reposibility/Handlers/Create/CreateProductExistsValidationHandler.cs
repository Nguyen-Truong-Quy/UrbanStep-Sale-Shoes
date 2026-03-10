using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public sealed class CreateProductExistsValidationHandler : ProductVariantValidationHandlerBase<CreateProductVariantValidationContext>
    {
        private readonly IRepository<Product, long> _productRepo;

        public CreateProductExistsValidationHandler(IRepository<Product, long> productRepo)
        {
            _productRepo = productRepo;
        }

        protected override async Task ValidateAsync(CreateProductVariantValidationContext context, CancellationToken ct)
        {
            var productExists = await _productRepo.AnyAsync(p => p.ProductID == context.Input.ProductId, ct);

            if (!productExists)
                throw new KeyNotFoundException($"ProductId={context.Input.ProductId} không tồn tại.");
        }
    }
}
