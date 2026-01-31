using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Upload_File;
using UrbanStep.Application.UseCaseDTO.NewFolder;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantImage_UC
{
    public sealed class CreateVariantImage_UC
    {
        private readonly IRepository<VariantImage, int> _repo;
        private readonly IFileStorage _fileStorage; // 1. Inject Service Upload

        public CreateVariantImage_UC(IRepository<VariantImage, int> repo, IFileStorage fileStorage)
        {
            _repo = repo;
            _fileStorage = fileStorage;
        }

        public async Task<VariantImageOutputDTO> HandleAsync(VariantImageInputDTO input, CancellationToken ct = default)
        {
            // 1. Validate cơ bản
            if (input.VariantId <= 0)
                throw new ArgumentException("VariantId không hợp lệ.");

            string finalUrl = string.Empty;

            // 2. LOGIC QUAN TRỌNG: Kiểm tra File trước, sau đó mới đến URL
            if (input.ImageFile != null && input.ImageFile.Length > 0)
            {
                // A. Nếu có File -> Upload và lấy đường dẫn
                finalUrl = await _fileStorage.SaveVariantImageAsync(input.VariantId, input.ImageFile, ct);
            }
            else if (!string.IsNullOrWhiteSpace(input.Url))
            {
                // B. Nếu không có File nhưng có URL -> Dùng URL
                finalUrl = input.Url.Trim();
            }
            else
            {
                // C. Cả 2 đều trống -> Lỗi
                throw new ArgumentException("Bạn phải chọn File ảnh hoặc nhập URL.");
            }

            // 3. Kiểm tra trùng (Optional)
            bool existed = await _repo.AnyAsync(
                x => x.VariantId == input.VariantId && x.Url == finalUrl, ct
            );
            if (existed) throw new InvalidOperationException("Ảnh này đã tồn tại.");

            // 4. Tạo Entity
            // Lưu ý: Path và Url mình đang để giống nhau, bạn có thể tách nếu muốn
            var entity = VariantImage.Create(
                input.VariantId,
                path: finalUrl,
                url: finalUrl,
                input.SortOrder,
                input.DescriptionImg
            );

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}