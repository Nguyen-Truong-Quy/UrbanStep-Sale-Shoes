using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public static class CreateProductVariantValidationChain
    {
        public static IProductVariantValidationHandler<CreateProductVariantValidationContext> Build(
            IRepository<Product, long> productRepo,
            IRepository<ProductVariant, int> variantRepo)
        {
            var inputHandler = new CreateInputValidationHandler();

            var productExistsHandler = new CreateProductExistsValidationHandler(productRepo);

            var skuUniqueHandler = new CreateSkuUniqueValidationHandler(variantRepo);

            inputHandler
                .SetNext(productExistsHandler)
                .SetNext(skuUniqueHandler);

            return inputHandler;
        }
    }
}
