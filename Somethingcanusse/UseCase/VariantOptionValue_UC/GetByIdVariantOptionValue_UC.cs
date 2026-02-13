using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.getVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.UseCase.VariantOptionValue_UC
{
    public class GetByIdVariantOptionValue_UC
    {
        private readonly IRespository<VariantOptionValue> _respository;

        public GetByIdVariantOptionValue_UC(IRespository<VariantOptionValue> respository)
        {
            _respository = respository;
        }

        public async Task<VariantOptionValueOutput_DTO?> HandleAsync(getVariantOptionValueByID_Input input, CancellationToken ct)
        {
            var entity = await _respository.GetByIdAsync((input.VariantId, input.OptionalValueId), ct);
      
            if (entity == null) return null;
            return entity.ToResult();
        }
    }
}
