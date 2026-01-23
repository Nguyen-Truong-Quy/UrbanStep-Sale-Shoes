using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Price;
using UrbanStep.Application.Interface.Price.Caculate;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.VariantPrice_UC
{
    // Class này dùng để TÍNH TIỀN (Calculate)
    public sealed class GetPriceByVariantId_UC
    {
        private readonly IRepository<VariantPrice, int> _repo;

        public GetPriceByVariantId_UC(IRepository<VariantPrice, int> repo)
        {
            _repo = repo;
        }

        // Hàm này MỚI nhận CustomerRank
        public async Task<decimal> HandleAsync(int id, CustomerRank rank, CancellationToken ct)
        {
            var variantPriceEntity = await _repo.GetByIdAsync(id, ct);
            if (variantPriceEntity == null)
                throw new KeyNotFoundException($"Không tìm thấy bảng giá với Id = {id}");

            IPriceCalculator calculator = new BaseVariantPriceCalculator(variantPriceEntity);

            // Logic giảm giá theo Rank
            decimal discountRate = GetDiscountRate(rank);
            if (discountRate > 0)
            {
                calculator = new MemberRankDecorator(calculator, discountRate);
            }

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