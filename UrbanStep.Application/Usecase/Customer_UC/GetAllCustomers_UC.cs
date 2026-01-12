using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Usecase.Customer_UC
{
    public sealed class GetAllCustomers_UC
    {
        private readonly IRepository<Customer, int> _repo;

        public GetAllCustomers_UC(IRepository<Customer, int> repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<CustomerOutputDTO>> HandleAsync(CancellationToken ct = default)
        {
            var list = await _repo.Query(asNoTracking: true)
                .OrderByDescending(x => x.CustomerID)
                .Select(x => x.ToResult())
                .ToListAsync(ct);

            return list;
        }
    }
}
