using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.DeleteCustomerDTO;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Usecase.Customer_UC
{
    public sealed class DeleteCustomer_UC
    {
        private readonly IRepository<Customer, int> _repo;

        public DeleteCustomer_UC(IRepository<Customer, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteCustomerByID input, CancellationToken ct = default)
        {
            if (input.IDCustomer <= 0)
                throw new ArgumentException("IDCustomer không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.IDCustomer, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);
            return true;
        }
    }
}
