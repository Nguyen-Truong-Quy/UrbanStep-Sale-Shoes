using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.getVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC.Querry
{
    public sealed class GetVariantOptionValueByCompositeKey_UC
    {
        private readonly IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)> _repo;

        public GetVariantOptionValueByCompositeKey_UC(IRepository<VariantOptionValue, (int VariantId, int OptionalValueId)> repo)
        {
            _repo = repo;
        }

        public async Task<VariantOptionValueOutput_DTO> HandleAsync(getVariantOptionValueByID_Input input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0)
                throw new ArgumentException("VariantId is invalid.");

            if (input.OptionalValueId <= 0)
                throw new ArgumentException("OptionalValueId is invalid.");

            var entity = await _repo.GetByIdAsync((input.VariantId, input.OptionalValueId), ct);

            if (entity is null)
                throw new KeyNotFoundException("VariantOptionValue was not found by composite key.");

            return entity.ToResult();
        }
    }
}
