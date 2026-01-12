using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalType_UC
{
    public sealed class CreateOptionalType_UC
    {
        private readonly IRepository<OptionType, int> _repo;

        public CreateOptionalType_UC(IRepository<OptionType, int> repo)
        {
            _repo = repo;
        }

        public async Task<OptionalTypeOutput> HandleAsync(OptionalTypeInput input, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(input.Code))
                throw new ArgumentException("Code là bắt buộc.");

            if (string.IsNullOrWhiteSpace(input.Name))
                throw new ArgumentException("Name là bắt buộc.");

            // Chống trùng Code
            var existed = await _repo.AnyAsync(x => x.Code == input.Code, ct);
            if (existed)
                throw new InvalidOperationException("Code đã tồn tại.");

            var entity = input.ToEnity(); // OptionType.create(code,name) :contentReference[oaicite:6]{index=6}
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult(); // OptionalTypeOutput(Id, Code, Name) :contentReference[oaicite:7]{index=7}
        }
    }
}
