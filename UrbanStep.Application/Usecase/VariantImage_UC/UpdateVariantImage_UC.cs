using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImage.UpdateVariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EOptional;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantImage_UC
{
    public sealed class UpdateVariantImage_UC
    {
        private readonly IRepository<VariantImage, int> _repo;
        private readonly IRepository<OptionalValue, int> _optionalValueRepo;
        private readonly IRepository<VariantOptionValue, int> _variantOptionValueRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;

        public UpdateVariantImage_UC(
            IRepository<VariantImage, int> repo,
            IRepository<OptionalValue, int> optionalValueRepo,
            IRepository<VariantOptionValue, int> variantOptionValueRepo,
            IRepository<ProductVariant, int> variantRepo)
        {
            _repo = repo;
            _optionalValueRepo = optionalValueRepo;
            _variantOptionValueRepo = variantOptionValueRepo;
            _variantRepo = variantRepo;
        }

        public async Task<VariantImageOutputDTO> HandleAsync(int id, UpdateVariantImageInput input, CancellationToken ct = default)
        {
            if (id <= 0) throw new ArgumentException("Id khong hop le.");
            if (input.VariantId <= 0) throw new ArgumentException("VariantId khong hop le.");
            if (string.IsNullOrWhiteSpace(input.Url)) throw new ArgumentException("Url la bat buoc.");
            if (input.SortOrder < 0) throw new ArgumentException("SortOrder khong duoc am.");

            var variant = await _variantRepo.GetByIdAsync(input.VariantId, ct);
            if (variant is null)
                throw new KeyNotFoundException($"Khong tim thay VariantId={input.VariantId}.");

            var productId = variant.ProductId;

            if (input.OptionalValueId.HasValue)
            {
                if (input.OptionalValueId.Value <= 0)
                    throw new ArgumentException("OptionalValueId khong hop le.");

                bool optionalValueExists = await _optionalValueRepo.AnyAsync(
                    x => x.Id == input.OptionalValueId.Value,
                    ct);

                if (!optionalValueExists)
                    throw new KeyNotFoundException($"Khong tim thay OptionalValueId={input.OptionalValueId.Value}.");

                bool linkExists = await (
                    from link in _variantOptionValueRepo.Query(asNoTracking: true)
                    join pv in _variantRepo.Query(asNoTracking: true)
                        on link.VariantId equals pv.Id
                    where pv.ProductId == productId
                        && link.OptionalValueId == input.OptionalValueId.Value
                    select link
                ).AnyAsync(ct);

                if (!linkExists)
                    throw new InvalidOperationException(
                        "OptionalValue chua duoc gan cho product nay, khong the gan anh theo option.");

                bool optionImageExists = await _repo.AnyAsync(
                    x => x.Id != id
                        && x.ProductId == productId
                        && x.OptionalValueId == input.OptionalValueId.Value,
                    ct);

                if (optionImageExists)
                    throw new InvalidOperationException("OptionValue nay da co anh trong product.");
            }

            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Khong tim thay VariantImage voi Id={id}.");

            bool existedUrl = await _repo.AnyAsync(
                x => x.Id != id && x.ProductId == productId && x.Url == input.Url,
                ct);

            if (existedUrl)
                throw new InvalidOperationException("Url anh da ton tai cho product nay.");

            entity.ProductId = productId;
            entity.VariantId = input.VariantId;
            entity.OptionalValueId = input.OptionalValueId;
            entity.Path = input.Url;
            entity.Url = input.Url;
            entity.SortOrder = input.SortOrder;
            entity.DescriptionImg = input.DescriptionImg;

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
