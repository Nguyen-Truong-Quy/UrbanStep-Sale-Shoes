using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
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
            // 1. Validate cơ bản
            if (id <= 0) throw new ArgumentException("IDCustomer không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.Name)) throw new ArgumentException("Name là bắt buộc.");
            if (string.IsNullOrWhiteSpace(input.address)) throw new ArgumentException("Address là bắt buộc.");

            // 2. Query Entity (Kèm theo bảng phụ Property)
            var entity = await _repo.Query(asNoTracking: false)
                .Include(x => x.CustomerProperty) // <--- QUAN TRỌNG: Phải Load bảng phụ lên
                .FirstOrDefaultAsync(x => x.CustomerID == id, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Customer với ID = {id}");

            // 3. Update thông tin cơ bản
            entity.IMG = input.IMG;
            entity.Name = input.Name;
            entity.Description = input.Description;
            entity.sdt = input.sdt;
            entity.address = input.address;
            entity.Date = input.Date;

            if (input.Rank.HasValue)
            {
                // Kiểm tra phòng hờ: Nếu data cũ chưa có bảng phụ thì tạo mới luôn
                if (entity.CustomerProperty == null)
                {
                    entity.CustomerProperty = new CustomerProperty
                    {
                        CustomerId = id // Gán ID cho chắc chắn (dù EF tự hiểu)
                    };
                }
                entity.CustomerProperty.Rank = input.Rank.Value;
            }
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
