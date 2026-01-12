using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Role_DTO.DeleteRole;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.Role_UC
{
    public sealed class DeleteRole_UC
    {
        private readonly IRepository<Role, int> _repo;

        public DeleteRole_UC(IRepository<Role, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteRoleInput input, CancellationToken ct = default)
        {
            if (input.IDRole <= 0)
                throw new ArgumentException("IDRole không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.IDRole, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
