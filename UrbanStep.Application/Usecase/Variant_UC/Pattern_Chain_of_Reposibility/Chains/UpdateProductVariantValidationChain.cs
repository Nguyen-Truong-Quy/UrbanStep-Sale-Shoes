using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public static class UpdateProductVariantValidationChain
    {
        public static IProductVariantValidationHandler<UpdateProductVariantValidationContext> Build(
            IRepository<Product, long> productRepo,
            IRepository<ProductVariant, int> variantRepo)
        {
            var inputHandler = new UpdateInputValidationHandler();
            var variantExistsHandler = new UpdateVariantExistsValidationHandler(variantRepo);
            var productExistsHandler = new UpdateProductExistsValidationHandler(productRepo);
            var skuUniqueHandler = new UpdateSkuUniqueValidationHandler(variantRepo);

            inputHandler
                .SetNext(variantExistsHandler)
                .SetNext(productExistsHandler)
                .SetNext(skuUniqueHandler);

            return inputHandler;
        }
    }
}
