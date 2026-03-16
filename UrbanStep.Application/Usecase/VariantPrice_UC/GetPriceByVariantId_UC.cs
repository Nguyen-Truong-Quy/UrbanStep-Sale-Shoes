using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Price.Decorator.Caculate;
using UrbanStep.Application.Interface.Price.Decorator.Interface;
using UrbanStep.Application.Interface.Price.Strategy.Caculate; // Cần namespace này cho StrategyBasedPriceCalculator
using UrbanStep.Application.Interface.Price.Strategy.Interface;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class GetPriceByVariantId_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;
        private readonly IPriceStrategySelector _strategySelector;

        public GetPriceByVariantId_UC(
            IRepository<VariantPrice, int> repo,
            IPriceStrategySelector strategySelector)
        {
            _repo = repo;
            _strategySelector = strategySelector;
        }

        public async Task<decimal> HandleAsync(int variantPriceId, CustomerRank rank, CancellationToken ct)
        {
            if (variantPriceId <= 0)
                throw new ArgumentException("variantPriceId không hợp lệ.", nameof(variantPriceId));

            var variantPriceEntity = await _repo.GetByIdAsync(variantPriceId, ct);
            if (variantPriceEntity == null)
                throw new KeyNotFoundException($"Không tìm thấy bảng giá với Id = {variantPriceId}");

            var priceStrategy = _strategySelector.Select(variantPriceEntity, DateTime.UtcNow);

            // --- BƯỚC 2: Khởi tạo Calculator với Strategy đã chọn ---
            IPriceCalculator calculator = new StrategyBasedPriceCalculator(priceStrategy, variantPriceEntity);

            // --- BƯỚC 3: Áp dụng Decorator (Giảm giá theo Rank) ---
            decimal discountRate = GetDiscountRate(rank);

            if (discountRate > 0)
            {
                // Bọc (Wrap) calculator hiện tại bằng MemberRankDecorator
                calculator = new MemberRankDecorator(calculator, discountRate);
            }

            // --- BƯỚC 4: Tính toán kết quả cuối cùng ---
            var finalPrice = calculator.CalculatePrice();
            return finalPrice < 0m ? 0m : finalPrice;
        }

        private decimal GetDiscountRate(CustomerRank rank)
        {
            return rank switch
            {
                CustomerRank.Silver => 0.03m,
                CustomerRank.Gold => 0.07m,
                CustomerRank.Diamond => 0.10m,
                _ => 0m
            };
        }
    }
}
