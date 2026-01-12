using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OrderDetail_DTO;
using UrbanStep.Application.UseCaseDTO.OrderDetails_DTO.UpdateOrderDetails;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.OrderDetail_UC
{
    public sealed class UpdateOrderDetail_UC
    {
        private readonly IRepository<OrderDetail, int> _repo;

        public UpdateOrderDetail_UC(IRepository<OrderDetail, int> repo)
        {
            _repo = repo;
        }

        public async Task<OrderDetailOutputDTO> HandleAsync(
            int orderId,
            long? productId,
            int productVariantId,
            InputUpdateOrderDetails input,
            CancellationToken ct = default)
        {
            if (orderId <= 0) throw new ArgumentException("orderId không hợp lệ.");
            if (productVariantId <= 0) throw new ArgumentException("productVariantId không hợp lệ.");
            if (input.Quantity <= 0) throw new ArgumentException("Quantity phải > 0.");
            if (input.UnitPrice < 0) throw new ArgumentException("UnitPrice không được âm.");
            if (input.Discount < 0) throw new ArgumentException("Discount không được âm.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x =>
                    x.OrderID == orderId
                    && x.ProductVariantID == productVariantId
                    && x.ProductID == productId, ct);

            if (entity is null)
                throw new KeyNotFoundException("Không tìm thấy OrderDetail để update.");

            entity.Quantity = input.Quantity;
            entity.UnitPrice = input.UnitPrice;
            entity.Discount = input.Discount;

            // Nếu TotalPrice là computed trong domain, OK.
            // Nếu TotalPrice cần tự set thì set ở đây, tuỳ domain:
            // entity.TotalPrice = (input.UnitPrice - input.Discount) * input.Quantity;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
