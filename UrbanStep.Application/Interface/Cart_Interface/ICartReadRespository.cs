using UrbanStep.Domain.Entity.ECart;
using UrbanStep.Domain.Entity.EOptional;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Interface.Cart_Interface
{
    public interface ICartReadRespository
    {
        Task ClearAsync(int userId, CancellationToken ct);
        Task<Cart?> GetByUserAsync(int userId, CancellationToken ct = default);
        Task<Dictionary<int, ProductVariant>> GetVariantsAsync(int[] variantIds, CancellationToken ct = default);

        Task<OptionalValue?> GetOptionalValueAsync(int id, CancellationToken ct);
    }
}
