using UrbanStep.Application.Abstractions.Events;
using UrbanStep.Application.Events;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.UpdateDTO;
using UrbanStep.Application.Usecase.ProductVariant_UC.Pattern_Chain_of_Reposibility;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.ProductVariant_UC
{
    public sealed class UpdateProductVariant_UC
    {
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IUnitOfWorkApplication _uow;
        private readonly IProductVariantValidationHandler<UpdateProductVariantValidationContext> _validationChain;
        private readonly IAppEventDispatcher _eventDispatcher;

        public UpdateProductVariant_UC(
            IRepository<ProductVariant, int> variantRepo,
            IRepository<Product, long> productRepo,
            IUnitOfWorkApplication uow,
            IAppEventDispatcher eventDispatcher)
        {
            _variantRepo = variantRepo;
            _uow = uow;
            _eventDispatcher = eventDispatcher;
            _validationChain = UpdateProductVariantValidationChain.Build(productRepo, variantRepo);
        }

        public async Task<ProductVariantOutput> HandleAsync(UpdateDTO_ProductVariant input, CancellationToken ct = default)
        {
            var context = new UpdateProductVariantValidationContext(input);
            await _validationChain.HandleAsync(context, ct);

            var entity = context.Entity!;
            var oldQty = entity.Quantity;

            entity.ProductId = context.Input.ProductId;
            entity.SKU = context.NormalizedSku;
            entity.Status = context.Input.Status;
            entity.Quantity = context.Input.Quantity;
            entity.VariantName = context.NormalizedVariantName;

            _variantRepo.Update(entity);

            if (entity.Quantity > oldQty)
            {
                await _eventDispatcher.PublishAsync(
                    new ProductRestockedEvent(
                        entity.ProductId,
                        entity.Id,
                        oldQty,
                        entity.Quantity,
                        DateTime.UtcNow),
                    ct);
            }

            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
