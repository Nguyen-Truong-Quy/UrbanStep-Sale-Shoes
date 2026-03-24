using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO.UpdateOptionalValue_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalValue_UC
{
    public sealed class UpdateOptionalValue_UC
    {
        private readonly IRepository<OptionalValue, int> _repo;

        public UpdateOptionalValue_UC(IRepository<OptionalValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<OptionalValueOutput> HandleAsync(UpdateOptionalValueInput input, CancellationToken ct = default)
        {
            if (input.id <= 0) throw new ArgumentException("Id không hợp lệ.");
            if (input.OptionTypeId <= 0) throw new ArgumentException("OptionTypeId không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.Value)) throw new ArgumentException("Giá trị là bắt buộc.");
            if (input.SortOrder < 0) throw new ArgumentException("Thứ tự sắp xếp không được âm.");
            if (input.Price < 0) throw new ArgumentException("Giá không được âm.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.Id == input.id, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy OptionalValue với Id = {input.id}");

            // Optional: chống trùng Value trong cùng OptionTypeId (trừ chính nó)
            bool existed = await _repo.AnyAsync(
                x => x.Id != input.id && x.OptionTypeId == input.OptionTypeId && x.Value == input.Value,
                ct
            );
            if (existed)
                throw new InvalidOperationException("OptionalValue đã tồn tại trong OptionType này.");

            entity.OptionTypeId = input.OptionTypeId;
            entity.Value = input.Value;
            entity.SortOrder = input.SortOrder;
            entity.Price = input.Price;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
