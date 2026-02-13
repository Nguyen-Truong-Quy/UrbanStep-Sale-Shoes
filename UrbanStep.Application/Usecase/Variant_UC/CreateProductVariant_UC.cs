using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC
{
    public sealed class CreateProductVariant_UC
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IRepository<Product, long> _productRepo;
        private readonly IUnitOfWorkApplication _uow;

        public CreateProductVariant_UC(
            IRepository<ProductVariant, int> variantRepo,
            IRepository<Product, long> productRepo,
            IUnitOfWorkApplication uow)
        {
            _variantRepo = variantRepo;
            _productRepo = productRepo;
            _uow = uow;
        }

        public async Task<ProductVariantOutput> HandleAsync(ProductVariantInput input, CancellationToken ct = default)
        {
            // 1) Validate input trước
            if (input.ProductId <= 0)
                throw new ArgumentException("ProductId không hợp lệ.");

            if (string.IsNullOrWhiteSpace(input.SKU))
                throw new ArgumentException("SKU là bắt buộc.");

            if (string.IsNullOrWhiteSpace(input.VariantName))
                throw new ArgumentException("VariantName là bắt buộc.");

            if (input.Quantity < 0)
                throw new ArgumentException("Quantity không được âm.");

            var sku = input.SKU.Trim();
            var name = input.VariantName.Trim();

            // 2) Check FK: Product tồn tại không
            var productExists = await _productRepo.AnyAsync(p => p.ProductID == input.ProductId, ct);
            if (!productExists)
                throw new KeyNotFoundException($"ProductId={input.ProductId} không tồn tại.");

            // 3) Check unique SKU trong cùng Product
            var skuExists = await _variantRepo.AnyAsync(
                v => v.ProductId == input.ProductId && v.SKU == sku,
                ct);

            if (skuExists)
                throw new InvalidOperationException("SKU đã tồn tại trong product này.");

            // 4) Create entity (không set Id)
            var entity = new ProductVariantInput(
                input.ProductId,
                sku,
                input.Status,
                input.Quantity,
                name
            ).ToEnity();

            await _variantRepo.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
