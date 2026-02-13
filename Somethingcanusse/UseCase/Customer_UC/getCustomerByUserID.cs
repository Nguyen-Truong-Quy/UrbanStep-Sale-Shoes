using UrbanStep.Application.Interface.InterfaceCustomerRespo;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByUserID;

namespace UrbanStep.Application.UseCase.Customer_UC
{
    public class getCustomerByUserID
    {
        private IUnitOfWorkApplication _unitOfWorkApplication;
        private ICustomerRespo customerRespo;

        public getCustomerByUserID(IUnitOfWorkApplication unitOfWorkApplication, ICustomerRespo customerRespo)
        {
            _unitOfWorkApplication = unitOfWorkApplication;
            this.customerRespo = customerRespo;
        }

        public async Task<CustomerOutputDTO?> HandleAsync(CustomerGetCustomerByUserID_Request input,CancellationToken ct)
        {
            var entity = await customerRespo.GetCustomerByUserID(input.userid, ct);

            if (entity == null) return null;

            return entity.ToResult();
        }
    }
}
