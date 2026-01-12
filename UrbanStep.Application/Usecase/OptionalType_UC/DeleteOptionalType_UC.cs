using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.DeleteOptionalType_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalType_UC
{
    public sealed class DeleteOptionalType_UC
    {
        private readonly IRepository<OptionType, int> _repo;

        public DeleteOptionalType_UC(IRepository<OptionType, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteOptionalTypeInput input, CancellationToken ct = default)
        {
            if (input.OptionalTypeID <= 0)
                throw new ArgumentException("OptionalTypeID không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.OptionalTypeID, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
