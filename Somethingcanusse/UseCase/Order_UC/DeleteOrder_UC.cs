using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.DeleteOrder;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.UseCase.Order_UC
{
    public class DeleteOrder_UC
    {
        private IRespository<Order> _repo;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public DeleteOrder_UC(IRespository<Order> order,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repo = order;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<OrderOutputDTO?> HandleAsync(InputDeleteOrderByID input, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(input.OrderID, ct);
            if (entity == null) return null;

            _repo.Remove(entity);
            await _unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
