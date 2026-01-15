using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.DeleteVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC
{
    public sealed class DeleteVariantOptionValueById_UC
    {
        private readonly IRepository<VariantOptionValue, int> _repo;

        public DeleteVariantOptionValueById_UC(IRepository<VariantOptionValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteVariantOptionalValue_Input input, CancellationToken ct = default)
        {
            if (input.VariantOptionValue <= 0) throw new ArgumentException("Id (VariantOptionValue) không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.VariantOptionValue, ct);
            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }
}
