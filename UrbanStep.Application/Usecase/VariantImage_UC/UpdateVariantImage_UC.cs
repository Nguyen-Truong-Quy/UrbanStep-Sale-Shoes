using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImage.UpdateVariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantImage_UC
{
    public sealed class UpdateVariantImage_UC
    {
        private readonly IRepository<VariantImage, int> _repo;

        public UpdateVariantImage_UC(IRepository<VariantImage, int> repo)
        {
            _repo = repo;
        }

        public async Task<VariantImageOutputDTO> HandleAsync(int id, UpdateVariantImageInput input, CancellationToken ct = default)
        {
            if (id <= 0) throw new ArgumentException("Id không hợp lệ.");
            if (input.VariantId <= 0) throw new ArgumentException("VariantId không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.Url)) throw new ArgumentException("Url là bắt buộc.");
            if (input.SortOrder < 0) throw new ArgumentException("SortOrder không được âm.");

            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy VariantImage với Id = {id}");

            // Optional: chống trùng url cho cùng VariantId (trừ chính nó)
            bool existed = await _repo.AnyAsync(
                x => x.Id != id && x.VariantId == input.VariantId && x.Url == input.Url,
                ct
            );

            if (existed)
                throw new InvalidOperationException("Url ảnh đã tồn tại cho VariantId này.");

          
            entity.VariantId = input.VariantId;
            entity.Url = input.Url;
            entity.SortOrder = input.SortOrder;
            entity.DescriptionImg = input.DescriptionImg;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
