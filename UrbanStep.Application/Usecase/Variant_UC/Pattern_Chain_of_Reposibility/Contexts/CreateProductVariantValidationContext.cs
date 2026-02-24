using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;

namespace UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility
{
    public sealed class CreateProductVariantValidationContext
    {
        public CreateProductVariantValidationContext(ProductVariantInput input)
        {
            Input = input;
        }

        public ProductVariantInput Input { get; }
        public string NormalizedSku { get; set; } = string.Empty;
        public string NormalizedVariantName { get; set; } = string.Empty;
    }
}
