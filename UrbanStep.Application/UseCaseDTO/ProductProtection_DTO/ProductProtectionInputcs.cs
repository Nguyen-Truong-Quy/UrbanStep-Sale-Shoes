using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCaseDTO.ProductProtection_DTO
{
    public sealed record ProductProtectionInputcs(
        DateTime DateBuy,
        DateTime DateEnd,
        WarrantyStatus Status,
        long ProductId);
}
