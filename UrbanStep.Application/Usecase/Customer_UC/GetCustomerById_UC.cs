using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.getCustomerByID;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Usecase.Customer_UC
{
    public sealed class GetCustomerById_UC
    {
        private readonly IRepository<Customer, int> _repo;

        public GetCustomerById_UC(IRepository<Customer, int> repo)
        {
            _repo = repo;
        }

        public async Task<CustomerOutputDTO> HandleAsync(InputGetCustomerByID input, CancellationToken ct = default)
        {
            if (input.IDCustomer <= 0)
                throw new ArgumentException("IDCustomer không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.IDCustomer, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Customer với ID = {input.IDCustomer}");

            return entity.ToResult();
        }
    }
}
