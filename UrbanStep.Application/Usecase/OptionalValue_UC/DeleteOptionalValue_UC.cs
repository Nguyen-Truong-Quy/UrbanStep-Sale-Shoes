using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO.DeleteOptionalValue_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalValue_UC
{
    public sealed class DeleteOptionalValue_UC
    {
        private readonly IRepository<OptionalValue, int> _repo;

        public DeleteOptionalValue_UC(IRepository<OptionalValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteOptionalValueInput input, CancellationToken ct = default)
        {
            if (input.Id <= 0)
                throw new ArgumentException("Id không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.Id, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
