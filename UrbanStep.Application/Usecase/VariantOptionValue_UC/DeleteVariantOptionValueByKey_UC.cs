using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.DeleteVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC
{
    public sealed class DeleteVariantOptionValueByKey_UC
    {
        private readonly IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)> _repo;

        public DeleteVariantOptionValueByKey_UC(IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteVariantOptionalValueByKey_Input input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0)
                throw new ArgumentException("VariantId không hợp lệ.");

            if (input.OptionalValueId <= 0)
                throw new ArgumentException("OptionalValueId không hợp lệ.");

            var entity = await _repo.GetByIdAsync((input.VariantId, input.OptionalValueId), ct);
            if (entity is null)
                return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);
            return true;
        }
    }
}
