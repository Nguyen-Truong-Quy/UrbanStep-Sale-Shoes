using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC
{
    public sealed class CreateVariantOptionValue_UC
    {
        private readonly IRepository<VariantOptionValue, int> _repo;

        public CreateVariantOptionValue_UC(IRepository<VariantOptionValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<VariantOptionValueOutput_DTO> HandleAsync(VariantOptionValueInput_DTO input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0) 
                throw new ArgumentException("VariantId không hợp lệ.");

            if (input.OptionalValueId <= 0)
                throw new ArgumentException("OptionalValueId không hợp lệ.");

            // Chống trùng (VariantId + OptionalValueId)
            var existed = await _repo.AnyAsync(
                x => x.VariantId == input.VariantId && x.OptionalValueId == input.OptionalValueId,
                ct
            );
            if (existed)
                throw new InvalidOperationException("VariantOptionValue đã tồn tại (trùng VariantId + OptionalValueId).");

            var entity = input.ToEnity(); // mapping gọi VariantOptionValue.create(...) :contentReference[oaicite:7]{index=7}
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult(); // mapping output (VariantId, OptionalValueId) :contentReference[oaicite:8]{index=8}
        }
    }
}
