using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalValue_UC
{
    public sealed class CreateOptionalValue_UC
    {
        private readonly IRepository<OptionalValue, int> _repo;

        public CreateOptionalValue_UC(IRepository<OptionalValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<OptionalValueOutput> HandleAsync(OptionalValueInput input, CancellationToken ct = default)
        {
            if (input.OptionTypeId <= 0)
                throw new ArgumentException("OptionTypeId không hợp lệ.");

            if (string.IsNullOrWhiteSpace(input.Value))
                throw new ArgumentException("Giá trị là bắt buộc.");

            if (input.SortOrder < 0)
                throw new ArgumentException("Thứ tự sắp xếp không được âm.");

            if (input.Price < 0)
                throw new ArgumentException("Giá không được âm.");

            // Optional: chống trùng Value trong cùng OptionTypeId
            bool existed = await _repo.AnyAsync(
                x => x.OptionTypeId == input.OptionTypeId && x.Value == input.Value,
                ct
            );
            if (existed)
                throw new InvalidOperationException("OptionalValue đã tồn tại trong OptionType này.");

            var entity = input.ToEnity(); // OptionalValue.create(...) :contentReference[oaicite:7]{index=7}
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult(); // :contentReference[oaicite:8]{index=8}
        }
    }
}
