using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Order_DTO.DeleteOrder;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.Usecase.Order_UC
{
    public sealed class DeleteOrderById_UC
    {
        private readonly IRepository<Order, int> _repo;

        public DeleteOrderById_UC(IRepository<Order, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(InputDeleteOrderByID input, CancellationToken ct = default)
        {
            if (input.OrderID <= 0) throw new ArgumentException("OrderID không hợp lệ.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.OrderID == input.OrderID, ct);

            if (entity is null) return false;

            // Soft delete
            entity.Status = false;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return true;

            // Hard delete (nếu cần):
            // _repo.Remove(entity);
            // await _repo.SaveChangesAsync(ct);
            // return true;
        }
    }
}
