using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.UpdateOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class UpdateOrderByIdOrderCustomer_UC
    {
        private readonly IRepository<Order, int> _repo;

        public UpdateOrderByIdOrderCustomer_UC(IRepository<Order, int> repo)
        {
            _repo = repo;
        }

        public async Task<OrderOutputDTO> HandleAsync(InputUpdateOrderByIdOrderCustomer input, CancellationToken ct = default)
        {
            if (input.OrderID <= 0) throw new ArgumentException("OrderID không hợp lệ.");
            if (input.CustomerID <= 0) throw new ArgumentException("CustomerID không hợp lệ.");
            if (input.GrandTotal < 0) throw new ArgumentException("GrandTotal không được âm.");

            var statusEnum = (OrderStatus)input.OrderStatus;
            if (!Enum.IsDefined(typeof(OrderStatus), statusEnum))
                throw new ArgumentException("OrderStatus không hợp lệ (không thuộc enum).");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.OrderID == input.OrderID, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Order với ID = {input.OrderID}");

            entity.IDCustomer = input.CustomerID;
            entity.OrderStatus = statusEnum;

            // Nếu bạn muốn Order tự tính GrandTotal thì COMMENT dòng này:
            //entity.GrandTotal = input.GrandTotal;

            entity.Status = input.Status;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
