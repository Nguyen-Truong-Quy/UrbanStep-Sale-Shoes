using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Price.Decorator;
using UrbanStep.Application.Interface.Price.Decorator.Caculate;
using UrbanStep.Application.Interface.Price.Strategy;
using UrbanStep.Application.Interface.Price.Strategy.Caculate; // Cần namespace này cho StrategyBasedPriceCalculator
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    public sealed class GetPriceByVariantId_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;

        public GetPriceByVariantId_UC(IRepository<VariantPrice, int> repo)
        {
            _repo = repo;
        }

        public async Task<decimal> HandleAsync(int id, CustomerRank rank, CancellationToken ct)
        {
            var variantPriceEntity = await _repo.GetByIdAsync(id, ct);
            if (variantPriceEntity == null)
                throw new KeyNotFoundException($"Không tìm thấy bảng giá với Id = {id}");

            // --- BƯỚC 1: Chọn Strategy (Chiến lược giá) ---
            IPriceStrategy priceStrategy;

            // Giả lập logic check sự kiện (thực tế có thể check ngày tháng hoặc db)
            bool IsOnDiscounsEvent = true;

            if (IsOnDiscounsEvent)
            {
                priceStrategy = new DiscountPriceStrategy();
            }
            else
            {
                priceStrategy = new StandardPriceStrategy();
            }

            // --- BƯỚC 2: Khởi tạo Calculator với Strategy đã chọn ---
            // LƯU Ý: Phải dùng StrategyBasedPriceCalculator, KHÔNG dùng BaseVariantPriceCalculator
            // Constructor: (Strategy, Entity) - theo file StrategyBasedPriceCalculator.cs bạn gửi
            IPriceCalculator calculator = new StrategyBasedPriceCalculator(priceStrategy, variantPriceEntity);

            // --- BƯỚC 3: Áp dụng Decorator (Giảm giá theo Rank) ---
            decimal discountRate = GetDiscountRate(rank);

            if (discountRate > 0)
            {
                // Bọc (Wrap) calculator hiện tại bằng MemberRankDecorator
                calculator = new MemberRankDecorator(calculator, discountRate);
            }

            // --- BƯỚC 4: Tính toán kết quả cuối cùng ---
            return calculator.CalculatePrice();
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