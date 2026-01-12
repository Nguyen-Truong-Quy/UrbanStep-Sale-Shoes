using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.GetOrderByID;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class GetOrderById_UC
    {
        private readonly IRepository<Order, int> _repo;

        public GetOrderById_UC(IRepository<Order, int> repo)
        {
            _repo = repo;
        }

        public async Task<OrderOutputDTO> HandleAsync(InputGetOrderByID input, CancellationToken ct = default)
        {
            if (input.OrderID <= 0) throw new ArgumentException("OrderID không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.OrderID, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Order với ID = {input.OrderID}");

            return entity.ToResult();
        }
    }
}
