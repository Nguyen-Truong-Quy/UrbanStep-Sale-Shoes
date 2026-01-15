using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.UpdateVariantOptionalValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantOptionValue_UC
{
    public sealed class UpdateVariantOptionValueById_UC
    {
        private readonly IRepository<VariantOptionValue, int> _repo;

        public UpdateVariantOptionValueById_UC(IRepository<VariantOptionValue, int> repo)
        {
            _repo = repo;
        }

        public async Task<VariantOptionValueOutput_DTO> HandleAsync(UpdateVariantOptionValueById_Input input, CancellationToken ct = default)
        {
            if (input.VariantOptionValue <= 0) throw new ArgumentException("Id (VariantOptionValue) không hợp lệ.");
            if (input.VariantId <= 0) throw new ArgumentException("VariantId không hợp lệ.");

            // Vì IRepository key int, mình dùng GetByIdAsync cho nhanh
            var entity = await _repo.GetByIdAsync(input.VariantOptionValue, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy VariantOptionValue với Id = {input.VariantOptionValue}");

            // Optional: chống trùng sau khi đổi VariantId
            var existed = await _repo.AnyAsync(
                x => x.VariantId == input.VariantId && x.OptionalValueId == entity.OptionalValueId,
                ct
            );
            if (existed)
                throw new InvalidOperationException("Đổi VariantId sẽ tạo bản ghi trùng (VariantId + OptionalValueId).");

            // Update (nếu entity private set thì cần method domain, ví dụ entity.UpdateVariantId(input.VariantId))
            entity.VariantId = input.VariantId;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
