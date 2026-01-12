using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getVariantPriceById;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.VariantPriceInput_Output;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class GetVariantPriceById_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;

        public GetVariantPriceById_UC(IRepository<VariantPrice, int> repo) => _repo = repo;

        public async Task<VariantPriceOutputDTO?> HandleAsync(getVariantPriceById_Input input, CancellationToken ct = default)
        {
            if (input.Id <= 0) throw new ArgumentException("Id không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.Id, ct);
            return entity?.ToResult();
        }
    }
}
