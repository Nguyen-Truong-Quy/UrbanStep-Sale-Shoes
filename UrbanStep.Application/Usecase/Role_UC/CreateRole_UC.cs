using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Role_DTO;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Role_UC
{
    public sealed class CreateRole_UC
    {
        private readonly IRepository<Role, int> _repo;

        public CreateRole_UC(IRepository<Role, int> repo)
        {
            _repo = repo;
        }

        public async Task<RoleOutputDTO> HandleAsync(RoleDTOInput input, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(input.TenRole))
                throw new ArgumentException("TenRole là bắt buộc.");

            // Chống trùng tên role
            bool existed = await _repo.AnyAsync(x => x.TenRole == input.TenRole, ct);
            if (existed)
                throw new InvalidOperationException("Tên role đã tồn tại.");

            var entity = input.ToEnity(); // Role.Create(input.TenRole)
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
