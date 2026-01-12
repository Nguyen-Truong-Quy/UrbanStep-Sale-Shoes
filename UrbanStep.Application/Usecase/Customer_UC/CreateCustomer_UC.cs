using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Usecase.Customer_UC
{
    public sealed class CreateCustomer_UC
    {
        private readonly IRepository<Customer, int> _repo;

        public CreateCustomer_UC(IRepository<Customer, int> repo)
        {
            _repo = repo;
        }

        public async Task<CustomerOutputDTO> HandleAsync(CustomerInputDTO input, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(input.Name))
                throw new ArgumentException("Name là bắt buộc.");

            if (string.IsNullOrWhiteSpace(input.address))
                throw new ArgumentException("address là bắt buộc.");

            if (input.IDAccount <= 0)
                throw new ArgumentException("IDAccount không hợp lệ.");

            // Optional: nếu mỗi Account chỉ có 1 Customer profile thì bật check này
            bool existedProfile = await _repo.AnyAsync(x => x.IDAccount == input.IDAccount, ct);
            if (existedProfile) throw new InvalidOperationException("Account này đã có Customer.");

            var entity = input.ToEntity(); // Customer.create(...) theo mapping :contentReference[oaicite:7]{index=7}

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
