using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OrderDetail_DTO;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.OrderDetail_UC
{
    public sealed class GetOrderDetailsByOrderId_UC
    {
        private readonly IRepository<OrderDetail, int> _repo;

        public GetOrderDetailsByOrderId_UC(IRepository<OrderDetail, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<OrderDetailOutputDTO>> HandleAsync(int orderId, CancellationToken ct = default)
        {
            if (orderId <= 0) throw new ArgumentException("orderId không hợp lệ.");

            var list = await _repo.Query(asNoTracking: true)
                .Where(x => x.OrderID == orderId)
                .OrderBy(x => x.ProductVariantID)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
