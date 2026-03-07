using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.DeleteVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC
{
    public sealed class DeleteVariantOptionValueByKey_UC
    {
        private readonly IRepository<VariantOptionValue, int> _repo;

        public DeleteVariantOptionValueByKey_UC(IRepository<VariantOptionValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<bool> HandleAsync(DeleteVariantOptionalValueByKey_Input input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0)
                throw new ArgumentException("VariantId không hợp lệ.");

            if (input.OptionalValueId <= 0)
                throw new ArgumentException("OptionalValueId không hợp lệ.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(
                    x => x.VariantId == input.VariantId && x.OptionalValueId == input.OptionalValueId,
                    ct
                );

            if (entity is null) return false;

            _repo.Remove(entity);
            await _repo.SaveChangesAsync(ct);
            return true;
        }
    }
}
