using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.GetByIdOptionalType_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalType_UC
{
    public sealed class GetOptionalTypeById_UC
    {
        private readonly IRepository<OptionType, int> _repo;

        public GetOptionalTypeById_UC(IRepository<OptionType, int> repo)
        {
            _repo = repo;
        }

        public async Task<OptionalTypeOutput> HandleAsync(GetByIdOptionalTypeInput input, CancellationToken ct = default)
        {
            if (input.OptionalTypeID <= 0)
                throw new ArgumentException("OptionalTypeID không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.OptionalTypeID, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy OptionType với Id = {input.OptionalTypeID}");

            return entity.ToResult();
        }
    }
}
