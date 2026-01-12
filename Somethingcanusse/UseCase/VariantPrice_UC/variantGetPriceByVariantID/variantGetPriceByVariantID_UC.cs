using UrbanStep.Application.Interface.Interface_VariantPriceRespo;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;

namespace UrbanStep.Application.UseCase.VariantPrice_UC.variantGetPriceByVariantID
{
    public class variantGetPriceByVariantID_UC
    {
        private readonly IVariantPriceRespo variantPriceRespo;

        public variantGetPriceByVariantID_UC(IVariantPriceRespo variantPriceRespo)
        {
            this.variantPriceRespo = variantPriceRespo;
        }

        public async Task<variantGetPriceByVariantID_Output?> HandleAysnc(VariantGetPriceByVariantID_Input input,CancellationToken ct)
        {
            var Entity = variantPriceRespo.variantGetPriceByVariantID(input.variantID,ct);

            var Result = new variantGetPriceByVariantID_Output(Entity.Result.Price, Entity.Result.DiscountPrice);

            return Result;
        }
    }
}
