using Microsoft.AspNetCore.Http;

namespace UrbanStep.Application.UseCaseDTO.NewFolder
{
    public sealed record VariantImageInputDTO(
         int VariantId,
         IFormFile? ImageFile,
         string? Url,
         int SortOrder,
         string DescriptionImg
        );
    
       
    
}
