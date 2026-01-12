using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO.UpdateCustomerDTO;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Usecase.Customer_UC
{
    public sealed class UpdateCustomer_UC
    {
        private readonly IRepository<Customer, int> _repo;

        public UpdateCustomer_UC(IRepository<Customer, int> repo)
        {
            _repo = repo;
        }

        public async Task<CustomerOutputDTO> HandleAsync(int id, InputUpdateCustomerDTO input, CancellationToken ct = default)
        {
            if (id <= 0) throw new ArgumentException("IDCustomer không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.Name)) throw new ArgumentException("Name là bắt buộc.");
            if (string.IsNullOrWhiteSpace(input.address)) throw new ArgumentException("address là bắt buộc.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.CustomerID == id, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Customer với ID = {id}");

            // Nếu domain cho phép set trực tiếp:
            entity.IMG = input.IMG;
            entity.Name = input.Name;
            entity.Description = input.Description;
            entity.sdt = input.sdt;
            entity.address = input.address;
            entity.Date = input.Date;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
