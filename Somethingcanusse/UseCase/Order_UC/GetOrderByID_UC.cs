using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO;
using UrbanStep.Application.UseCaseDTO.Order_DTO.GetOrderByID;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Domain.Entity.E_Order;

namespace UrbanStep.Application.UseCase.Order_UC
{
    public class GetOrderByID_UC
    {
        private IRespository<Order> _repo;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public GetOrderByID_UC(IRespository<Order> repo,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repo = repo;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<OrderOutputDTO?> HandleAsync(InputGetOrderByID input, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(input.OrderID, ct);

            if (entity == null) return null;

            return entity.ToResult();
        }
    }
}
