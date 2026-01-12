using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.CreateVariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.VariantPriceInput_Output;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class CreateVariantPrice_UC
    {
        private readonly IRepository<VariantPrice, int> _priceRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly IUnitOfWorkApplication _uow;

        public CreateVariantPrice_UC(
            IRepository<VariantPrice, int> priceRepo,
            IRepository<ProductVariant, int> variantRepo,
            IUnitOfWorkApplication uow)
        {
            _priceRepo = priceRepo;
            _variantRepo = variantRepo;
            _uow = uow;
        }

        public async Task<VariantPriceOutputDTO> HandleAsync(CreateVariantPriceDTO_Input input, CancellationToken ct = default)
        {
            if (input.VariantId <= 0) throw new ArgumentException("VariantId không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.Currency)) throw new ArgumentException("Currency là bắt buộc.");
            if (input.Price < 0) throw new ArgumentException("Price không được âm.");
            if (input.DiscountPrice < 0) throw new ArgumentException("DiscountPrice không được âm.");
            if (input.DiscountPrice > input.Price) throw new ArgumentException("DiscountPrice không được lớn hơn Price.");

            if (input.ValidFrom.HasValue && input.ValidTo.HasValue && input.ValidFrom.Value > input.ValidTo.Value)
                throw new ArgumentException("ValidFrom phải <= ValidTo.");

            var variantExists = await _variantRepo.AnyAsync(v => v.Id == input.VariantId, ct);
            if (!variantExists) throw new KeyNotFoundException($"VariantId={input.VariantId} không tồn tại.");

            var currency = input.Currency.Trim().ToUpperInvariant();

            // OPTIONAL: chặn trùng "VariantId + Currency + ValidFrom + ValidTo"
            var duplicate = await _priceRepo.AnyAsync(p =>
                p.VariantId == input.VariantId &&
                p.Currency == currency &&
                p.ValidFrom == input.ValidFrom &&
                p.ValidTo == input.ValidTo, ct);

            if (duplicate) throw new InvalidOperationException("VariantPrice bị trùng (VariantId + Currency + ValidFrom/ValidTo).");

            var dto = new VariantPriceInputDTO(
                input.VariantId,
                currency,
                input.Price,
                input.DiscountPrice,
                input.Status,
                input.ValidFrom,
                input.ValidTo
            );

            var entity = dto.ToEnity();
            await _priceRepo.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
