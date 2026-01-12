using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.NewFolder;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantImage_UC
{
    public sealed class CreateVariantImage_UC
    {
        private readonly IRepository<VariantImage, int> _repo;

        public CreateVariantImage_UC(IRepository<VariantImage, int> repo)
        {
            _repo = repo;
        }

        public async Task<VariantImageOutputDTO> HandleAsync(VariantImageInputDTO input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0)
                throw new ArgumentException("VariantId không hợp lệ.");

            if (string.IsNullOrWhiteSpace(input.Url))
                throw new ArgumentException("Url là bắt buộc.");

            if (input.SortOrder < 0)
                throw new ArgumentException("SortOrder không được âm.");

            // Nếu muốn chống trùng URL cho cùng VariantId (tuỳ rule)
            bool existed = await _repo.AnyAsync(
                x => x.VariantId == input.VariantId && x.Url == input.Url,
                ct
            );

            if (existed)
                throw new InvalidOperationException("Ảnh này đã tồn tại cho VariantId.");

            var entity = input.ToEntity();

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
