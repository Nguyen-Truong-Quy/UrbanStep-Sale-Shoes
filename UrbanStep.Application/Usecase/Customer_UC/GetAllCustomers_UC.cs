using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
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
                .Include(x => x.CustomerProperty) // <--- BẮT BUỘC THÊM: Để lấy thông tin Rank
                .OrderByDescending(x => x.CustomerID)
                .ToListAsync(ct);

            // Map ở Client side (trong bộ nhớ) để tránh lỗi EF Core không dịch được hàm ToResult
            return list.Select(x => x.ToResult()).ToList();
        }
    }
}
