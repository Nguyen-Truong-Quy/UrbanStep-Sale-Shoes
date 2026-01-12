using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.UpdateVariantPrice;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.VariantPriceInput_Output;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class UpdateVariantPrice_UC
    {
        private readonly IRepository<VariantPrice, int> _priceRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IUnitOfWorkApplication _uow;

        public UpdateVariantPrice_UC(
            IRepository<VariantPrice, int> priceRepo,
            IRepository<ProductVariant, int> variantRepo,
            IUnitOfWorkApplication uow)
        {
            _priceRepo = priceRepo;
            _variantRepo = variantRepo;
            _uow = uow;
        }

        public async Task<VariantPriceOutputDTO> HandleAsync(UpdateVariantPriceInput input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0) throw new ArgumentException("VariantId không hợp lệ.");

            VariantPriceGuards.ValidateCurrency(input.Currency);
            VariantPriceGuards.ValidateMoney(input.Price, input.DiscountPrice);
            VariantPriceGuards.ValidateRange(input.ValidFrom, input.ValidTo);

            var currency = input.Currency.Trim();

            // FK check variant
            var variantExists = await _variantRepo.AnyAsync(v => v.Id == input.VariantId, ct);
            if (!variantExists) throw new KeyNotFoundException($"VariantId={input.VariantId} không tồn tại.");

            // Tìm bản ghi cần update: bản mới nhất theo ValidFrom trong VariantId+Currency
            var entity = await _priceRepo.Query(asNoTracking: false)
                .Where(p => p.VariantId == input.VariantId && p.Currency == currency)
                .OrderByDescending(p => p.ValidFrom ?? DateTime.MinValue)
                .ThenByDescending(p => p.Id)
                .FirstOrDefaultAsync(ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy VariantPrice cho VariantId={input.VariantId}, Currency={currency} để update.");

            // Update fields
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
