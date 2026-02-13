using Microsoft.AspNetCore.Http;
using UrbanStep.Application.UseCaseDTO.NewFolder;
using UrbanStep.Application.UseCaseDTO.VariantImage;

namespace UrbanStep.Application.UseCaseDTO.VariantImageDTO
{
    public static class VariantImageMapping
    {
        public static Domain.Entity.EVariant.VariantImage ToEntity(this VariantImageInputDTO input, string finalUrl)
        {
            return Domain.Entity.EVariant.VariantImage.Create(
                input.VariantId,
                finalUrl,    
                finalUrl,
                input.SortOrder,
                input.DescriptionImg
            );
        }

        public static VariantImageOutputDTO ToResult(this Domain.Entity.EVariant.VariantImage e)
        {
            return new VariantImageOutputDTO(
                e.Id,
                e.VariantId,
                e.Url,
                e.SortOrder,
                e.DescriptionImg
            );
        }
    }
}
