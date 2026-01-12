using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OrderDetails_DTO.DeleteOrderDetails;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.OrderDetail_UC
{
    public sealed class DeleteOrderDetail_UC
    {
        private readonly IRepository<OrderDetail, int> _repo;

        public DeleteOrderDetail_UC(IRepository<OrderDetail, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(InputDeleteOrderDetails input, CancellationToken ct = default)
        {
            if (input.OrderID <= 0) throw new ArgumentException("OrderID không hợp lệ.");
            if (input.ProductVariantID <= 0) throw new ArgumentException("ProductVariantID không hợp lệ.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x =>
                    x.OrderID == input.OrderID
                    && x.ProductVariantID == input.ProductVariantID
                    && x.ProductID == input.ProductID, ct);

            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
