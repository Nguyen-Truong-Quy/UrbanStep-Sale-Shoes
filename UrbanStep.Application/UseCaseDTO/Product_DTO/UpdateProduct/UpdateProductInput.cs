namespace UrbanStep.Application.UseCaseDTO.Product_DTO.UpdateProduct
{
    public sealed record UpdateProductInput(
        
            long ProductID,
            string ProductName,
            string ShortDescription,
            int Status,
            long AccessoriesID,
            long ProviderID,
            string Slug,
            string SKU,
            string RowVersionBase64   // bắt buộc
        );
}
