namespace UrbanStep.Application.UseCaseDTO.Product_DTO
{
    public sealed record ProductDTOInput(
        string ShortDescription,
        int Status,
        string ProductName,
        long AccessoriesID,
        long ProviderID,
        string Slug,
        string? SKU

    );


}
