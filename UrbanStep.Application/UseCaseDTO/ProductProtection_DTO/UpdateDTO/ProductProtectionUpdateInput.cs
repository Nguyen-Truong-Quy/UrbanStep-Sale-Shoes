using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCaseDTO.ProductProtection_DTO.UpdateDTO
{
    public sealed record ProductProtectionUpdateInput(
        long ProtectionProductId,
        DateTime DateBuy,
         DateTime DateEnd,
         WarrantyStatus Status);
}
