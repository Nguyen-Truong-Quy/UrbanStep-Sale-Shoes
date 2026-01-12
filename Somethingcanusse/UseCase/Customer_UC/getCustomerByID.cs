using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByID;
using UrbanStep.Application.UseCaseDTO.ProductOverView_DTO;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.UseCase.Customer_UC
{
    public class getCustomerByID
    {
        private IRespository<Customer> _repoCustomerGetID; //tạo biến repo bằng cách kế thừa phương thức IRespository
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public getCustomerByID(IRespository<Customer> productOverView,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repoCustomerGetID = productOverView;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<CustomerOutputDTO?> HandleAsync(InputGetCustomerByID input, CancellationToken ct)
        {
            var entity = await _repoCustomerGetID.GetByIdAsync(input.IDCustomer, ct);

            if (entity == null) return null;

            return entity.ToResult();
        }
    }
}
