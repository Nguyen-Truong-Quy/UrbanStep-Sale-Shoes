using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OrderDetail_DTO;
using UrbanStep.Application.UseCaseDTO.OrderDetails_DTO.getOrderDetailsByID;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.OrderDetail_UC
{
    public sealed class GetOrderDetailById_UC
    {
        private readonly IRepository<OrderDetail, int> _repo;

        public GetOrderDetailById_UC(IRepository<OrderDetail, int> repo)
        {
            _repo = repo;
        }

        public async Task<OrderDetailOutputDTO> HandleAsync(InputGetOrderDetailsById input, CancellationToken ct = default)
        {
            if (input.OrderID <= 0) throw new ArgumentException("OrderID không hợp lệ.");
            if (input.ProductVariantID <= 0) throw new ArgumentException("ProductVariantID không hợp lệ.");

            var entity = await _repo.Query(asNoTracking: true)
                .FirstOrDefaultAsync(x =>
                    x.OrderID == input.OrderID
                    && x.ProductVariantID == input.ProductVariantID
                    && x.ProductID == input.ProductID, ct);

            if (entity is null)
                throw new KeyNotFoundException("Không tìm thấy OrderDetail theo composite key đã cung cấp.");

            return entity.ToResult();
        }
    }
}
