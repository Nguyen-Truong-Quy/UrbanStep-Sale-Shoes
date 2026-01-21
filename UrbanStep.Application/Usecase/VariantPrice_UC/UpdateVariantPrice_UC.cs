using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.Pattern.Strategies.VariantPricePattern;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.UpdateVariantPrice;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class UpdateVariantPrice_UC
    {
        private readonly IRepository<VariantPrice, int> _priceRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IUnitOfWorkApplication _uow;

        private readonly IVariantPriceValidationStrategy _validator;
        private readonly IVariantPriceUpdateTargetStrategy _targetFinder;

        public UpdateVariantPrice_UC(
            IRepository<VariantPrice, int> priceRepo,
            IRepository<ProductVariant, int> variantRepo,
            IUnitOfWorkApplication uow,
            IVariantPriceValidationStrategy validator,
            IVariantPriceUpdateTargetStrategy targetFinder)
        {
            _priceRepo = priceRepo;
            _variantRepo = variantRepo;
            _uow = uow;
            _validator = validator;
            _targetFinder = targetFinder;
        }

        public async Task<VariantPriceOutputDTO> HandleAsync(UpdateVariantPriceInput input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0) throw new ArgumentException("VariantId không hợp lệ.");

            _validator.ValidateCurrency(input.Currency);
            _validator.ValidateMoney(input.Price, input.DiscountPrice);
            _validator.ValidateRange(input.ValidFrom, input.ValidTo);

            var currency = input.Currency.Trim();

            var variantExists = await _variantRepo.AnyAsync(v => v.Id == input.VariantId, ct);
            if (!variantExists) throw new KeyNotFoundException($"VariantId={input.VariantId} không tồn tại.");

            var entity = await _targetFinder.FindTargetAsync(_priceRepo, input.VariantId, currency, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy VariantPrice cho VariantId={input.VariantId}, Currency={currency} để update.");

            entity.Currency = currency;
            entity.Price = input.Price;
            entity.DiscountPrice = input.DiscountPrice;
            entity.Status = input.Status;
            entity.ValidFrom = input.ValidFrom;
            entity.ValidTo = input.ValidTo;

            _priceRepo.Update(entity);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
