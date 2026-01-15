namespace UrbanStep.Application.UseCaseDTO.NewFolder
{
    public sealed record VariantImageInputDTO(
         int VariantId,
         string? Path,
         string Url,
         int SortOrder,
         string DescriptionImg
        );
    
       
    
}
