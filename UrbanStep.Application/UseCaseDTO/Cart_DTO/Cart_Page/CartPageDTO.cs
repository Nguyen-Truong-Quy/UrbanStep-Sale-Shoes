using UrbanStep.Application.UseCaseDTO.Cart_DTO.Cart_Items;

namespace UrbanStep.Application.UseCaseDTO.Cart_DTO.Cart_Page
{
    public class CartPageDTO
    {
        public int CartId { get; init; }
        public int ItemsCount { get; init; }
        public decimal Subtotal { get; init; }
        public decimal DiscountTotal { get; init; }
        public decimal ShippingFee { get; init; }
        public decimal TaxTotal { get; init; }
        public decimal GrandTotal { get; init; }
        public IReadOnlyList<CartItemsDTO> Lines { get; init; } = [];
    }
}
