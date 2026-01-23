using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.UpdateDTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC
{
    public sealed class UpdateProductVariant_UC
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IRepository<Product, long> _productRepo;
        private readonly IUnitOfWorkApplication _uow;

        public UpdateProductVariant_UC(
            IRepository<ProductVariant, int> variantRepo,
            IRepository<Product, long> productRepo,
            IUnitOfWorkApplication uow)
        {
            _variantRepo = variantRepo;
            _productRepo = productRepo;
            _uow = uow;
        }

        public async Task<ProductVariantOutput> HandleAsync(UpdateDTO_ProductVariant input, CancellationToken ct = default)
        {
            if (input.Id <= 0) throw new ArgumentException("Id không hợp lệ.");
            if (input.ProductId <= 0) throw new ArgumentException("ProductId không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.SKU)) throw new ArgumentException("SKU là bắt buộc.");
            if (string.IsNullOrWhiteSpace(input.VariantName)) throw new ArgumentException("VariantName là bắt buộc.");
            if (input.Quantity < 0) throw new ArgumentException("Quantity không được âm.");

            var entity = await _variantRepo.GetByIdAsync(input.Id, ct);
            if (entity is null) throw new KeyNotFoundException($"Variant id={input.Id} không tồn tại.");

            var productExists = await _productRepo.AnyAsync(p => p.ProductID == input.ProductId, ct);
            if (!productExists) throw new KeyNotFoundException($"ProductId={input.ProductId} không tồn tại.");

            var sku = input.SKU.Trim();
            var name = input.VariantName.Trim();

            var skuUsedByOther = await _variantRepo.Query()
                .AnyAsync(v =>
                    v.ProductId == input.ProductId &&
                    v.SKU == sku &&
                    v.Id != input.Id,
                    ct);

            if (skuUsedByOther) throw new InvalidOperationException("SKU đã tồn tại trong product này.");

            // cập nhật field
            entity.ProductId = input.ProductId;
            entity.SKU = sku;
            entity.Status = input.Status;
            entity.Quantity = input.Quantity;
            entity.VariantName = name;

            _variantRepo.Update(entity);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
