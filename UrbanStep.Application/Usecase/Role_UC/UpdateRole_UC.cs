using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Role_DTO;
using UrbanStep.Application.UseCaseDTO.Role_DTO.UpdateRole;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Role_UC
{
    public sealed class UpdateRole_UC
    {
        private readonly IRepository<Role, int> _repo;

        public UpdateRole_UC(IRepository<Role, int> repo)
        {
            _repo = repo;
        }

        public async Task<RoleOutputDTO> HandleAsync(UpdateRoleDTO input, CancellationToken ct = default)
        {
            if (input.IDRole <= 0)
                throw new ArgumentException("IDRole không hợp lệ.");

            if (string.IsNullOrWhiteSpace(input.TenRole))
                throw new ArgumentException("TenRole là bắt buộc.");

            var entity = await _repo.GetByIdAsync(input.IDRole, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy Role với IDRole = {input.IDRole}");

            // Chống trùng tên (trừ chính nó)
            bool existed = await _repo.AnyAsync(
                x => x.IDRole != input.IDRole && x.TenRole == input.TenRole,
                ct
            );

            if (existed)
                throw new InvalidOperationException("Tên role đã tồn tại.");

            // Nếu TenRole là private set => đổi sang method trong domain, ví dụ: entity.UpdateName(input.TenRole);
            entity.TenRole = input.TenRole;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
