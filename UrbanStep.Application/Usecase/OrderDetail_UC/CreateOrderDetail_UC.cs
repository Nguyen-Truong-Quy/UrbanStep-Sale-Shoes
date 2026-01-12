using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OrderDetail_DTO;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.OrderDetail_UC
{
    public sealed class CreateOrderDetail_UC
    {
        private readonly IRepository<OrderDetail, int> _repo;

        public CreateOrderDetail_UC(IRepository<OrderDetail, int> repo)
        {
            _repo = repo;
        }

        public async Task<OrderDetailOutputDTO> HandleAsync(int orderId, OrderDetailInputDTO input, CancellationToken ct = default)
        {
            if (orderId <= 0) throw new ArgumentException("orderId không hợp lệ.");
            if (input.ProductVariantID <= 0) throw new ArgumentException("ProductVariantID không hợp lệ.");
            if (input.Quantity <= 0) throw new ArgumentException("Quantity phải > 0.");
            if (input.UnitPrice < 0) throw new ArgumentException("UnitPrice không được âm.");
            if (input.Discount < 0) throw new ArgumentException("Discount không được âm.");

            // Chống trùng item trong cùng order (cùng ProductID + ProductVariantID)
            var existed = await _repo.AnyAsync(x =>
                x.OrderID == orderId
                && x.ProductVariantID == input.ProductVariantID
                && x.ProductID == input.ProductID, ct);

            if (existed)
                throw new InvalidOperationException("OrderDetail đã tồn tại (trùng ProductID/ProductVariantID trong Order).");

            var entity = input.ToEntity(orderId); // mapping :contentReference[oaicite:6]{index=6}

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
