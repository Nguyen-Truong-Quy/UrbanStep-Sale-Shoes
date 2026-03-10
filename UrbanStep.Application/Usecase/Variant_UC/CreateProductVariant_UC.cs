using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC
{
    public sealed class CreateProductVariant_UC
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IUnitOfWorkApplication _uow;
        private readonly IProductVariantValidationHandler<CreateProductVariantValidationContext> _validationChain;

        public CreateProductVariant_UC(
            IRepository<ProductVariant, int> variantRepo,
            IRepository<Product, long> productRepo,
            IUnitOfWorkApplication uow)
        {
            _variantRepo = variantRepo;
            _uow = uow;
            _validationChain = CreateProductVariantValidationChain.Build(productRepo, variantRepo);
        }

        public async Task<ProductVariantOutput> HandleAsync(ProductVariantInput input, CancellationToken ct = default)
        {
            var context = new CreateProductVariantValidationContext(input);

            await _validationChain.HandleAsync(context, ct);

            var entity = new ProductVariantInput(
                context.Input.ProductId,
                context.NormalizedSku,
                context.Input.Status,
                context.Input.Quantity,
                context.NormalizedVariantName
            ).ToEnity();

            await _variantRepo.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
