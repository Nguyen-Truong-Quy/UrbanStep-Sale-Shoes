using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.getVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC
{
    public sealed class GetVariantOptionValueByCompositeKey_UC
    {
        private readonly IRepository<VariantOptionValue, int> _repo;

        public GetVariantOptionValueByCompositeKey_UC(IRepository<VariantOptionValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<VariantOptionValueOutput_DTO> HandleAsync(getVariantOptionValueByID_Input input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0) 
                throw new ArgumentException("VariantId không hợp lệ.");

            if (input.OptionalValueId <= 0) 
                throw new ArgumentException("OptionalValueId không hợp lệ.");

            var entity = await _repo.Query(asNoTracking: true)
                .FirstOrDefaultAsync(
                    x => x.VariantId == input.VariantId && x.OptionalValueId == input.OptionalValueId,
                    ct
                );

            if (entity is null)
                throw new KeyNotFoundException("Không tìm thấy VariantOptionValue theo VariantId + OptionalValueId.");

            return entity.ToResult();
        }
    }
}
