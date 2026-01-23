using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO; // Giả sử DTO nằm đây
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.UpdateVariantPrice;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class UpdateVariantPrice_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public UpdateVariantPrice_UC(IRepository<VariantPrice, int> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task HandleAsync(UpdateVariantPriceInput input, CancellationToken ct)
        {
            // 1. Validate input (dùng Guard hoặc check if tay)
            if (input.Price < 0) throw new ArgumentException("Price không được âm");

            // 2. Lấy data lên (Query trực tiếp, không cần Strategy tìm kiếm)
            var entity = await _repo.GetByIdAsync(input.VariantId, ct);

            if (entity is null) throw new KeyNotFoundException("Không tìm thấy giá để sửa.");

            // 3. Update
            entity.Price = input.Price;
            entity.DiscountPrice = input.DiscountPrice;
            entity.Currency = input.Currency;
            entity.ValidFrom = input.ValidFrom;
            entity.ValidTo = input.ValidTo;
            entity.Status = input.Status;

            // 4. Save
            await _uow.SaveChangesAsync(ct);
        }
    }
}