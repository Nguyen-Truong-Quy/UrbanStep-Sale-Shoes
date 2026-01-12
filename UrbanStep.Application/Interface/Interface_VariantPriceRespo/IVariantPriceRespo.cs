using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Interface.Interface_VariantPriceRespo
{
    public interface IVariantPriceRespo
    {
        Task<VariantPrice> variantGetPriceByVariantID(int idVariant, CancellationToken ct);
    }
}
