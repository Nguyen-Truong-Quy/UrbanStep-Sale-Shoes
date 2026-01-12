using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.UpdateOptionalType_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.Usecase.OptionalType_UC
{
    public sealed class UpdateOptionalType_UC
    {
        private readonly IRepository<OptionType, int> _repo;

        public UpdateOptionalType_UC(IRepository<OptionType, int> repo)
        {
            _repo = repo;
        }

        public async Task<OptionalTypeOutput> HandleAsync(UpdateOptionalTypeInput input, CancellationToken ct = default)
        {
            if (input.id <= 0)
                throw new ArgumentException("id không hợp lệ.");

            if (string.IsNullOrWhiteSpace(input.Code))
                throw new ArgumentException("Code là bắt buộc.");

            if (string.IsNullOrWhiteSpace(input.Name))
                throw new ArgumentException("Name là bắt buộc.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.Id == input.id, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy OptionType với Id = {input.id}");

            // Chống trùng Code (trừ chính nó)
            var existed = await _repo.AnyAsync(x => x.Id != input.id && x.Code == input.Code, ct);
            if (existed)
                throw new InvalidOperationException("Code đã tồn tại.");

            // Update
            entity.Code = input.Code;
            entity.Name = input.Name;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
