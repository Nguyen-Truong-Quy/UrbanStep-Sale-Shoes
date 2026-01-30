using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.Interface.Price.Decorator.Caculate
{
    public class MemberRankDecorator : PriceDecorator
    {
        private readonly decimal _discountRate; // Tỷ lệ giảm (VD: 0.03 cho 3%)

        public MemberRankDecorator(IPriceCalculator inner, decimal discountRate) : base(inner)
        {
            _discountRate = discountRate;
        }

        public override decimal CalculatePrice()
        {
            var price = base.CalculatePrice();

            // Logic: Giá sau giảm = Giá hiện tại - (Giá hiện tại * % Giảm)
            // Ví dụ: 100k - (100k * 0.03) = 97k
            return price - price * _discountRate;
        }
    }
}
