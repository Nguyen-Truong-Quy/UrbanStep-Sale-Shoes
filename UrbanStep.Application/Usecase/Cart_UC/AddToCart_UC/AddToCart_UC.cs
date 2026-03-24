using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Common.User;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Cart_UC;
using UrbanStep.Domain.Entity.ECart;
using UrbanStep.Domain.Entity.EProduct;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.Usecase.Cart_UC.AddToCart_UC
{
    public class AddToCart_UC
    {
        private readonly IRepository<Cart, int> _cartRepo;
        private readonly IRepository<CartItem, int> _cartItemRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly ICurrentUser _currentUser;
        private readonly ICartTotalsService _cartTotalsService;

        public AddToCart_UC(
            IRepository<Cart, int> cartRepo,
            IRepository<CartItem, int> cartItemRepo,
            IRepository<ProductVariant, int> variantRepo,
            ICurrentUser currentUser,
            ICartTotalsService cartTotalsService)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _variantRepo = variantRepo;
            _currentUser = currentUser;
            _cartTotalsService = cartTotalsService;
        }

        public async Task<int> ExecuteAsync(int productVariantId, int quantity, CancellationToken ct = default)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be > 0");

            var userId = _currentUser.UserId;

            var variant = await _variantRepo.Query(asNoTracking: true)
                .Include(v => v.Product)
                .Include(v => v.VariantPrices)
                .Include(v => v.VariantImages)
                .FirstOrDefaultAsync(v => v.Id == productVariantId, ct);

            if (variant is null) throw new KeyNotFoundException("Product variant not found");
            if (variant.Quantity <= 0) throw new InvalidOperationException("Sản phẩm đã hết hàng.");

            var cart = await _cartRepo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(c => c.UserID == userId && c.Status == 0, ct);

            if (cart is null)
            {
                cart = new Cart { UserID = userId, Status = 0 };
                await _cartRepo.AddAsync(cart, ct);
                await _cartRepo.SaveChangesAsync(ct); // lấy cart.ID
            }

            var item = await _cartItemRepo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(i => i.CartID == cart.ID && i.ProductVariantID == productVariantId, ct);

            if (item is null)
            {
                if (quantity > variant.Quantity)
                {
                    throw new InvalidOperationException($"Số lượng yêu cầu vượt tồn kho. Tồn kho hiện tại: {variant.Quantity}.");
                }

                var now = DateTime.UtcNow;
                var activePrice = variant.VariantPrices?
                    .Where(p =>
                        p.Status == PriceStatus.Active &&
                        (!p.ValidFrom.HasValue || p.ValidFrom.Value <= now) &&
                        (!p.ValidTo.HasValue || p.ValidTo.Value >= now))
                    .OrderByDescending(p => p.ValidFrom ?? DateTime.MinValue)
                    .ThenByDescending(p => p.Id)
                    .FirstOrDefault();

                var fallbackPrice = variant.VariantPrices?
                    .OrderByDescending(p => p.Id)
                    .FirstOrDefault();

                var selectedPrice = activePrice ?? fallbackPrice;
                var unitPrice = selectedPrice is null
                    ? 0m
                    : Math.Max(0m, selectedPrice.Price - selectedPrice.DiscountPrice);

                var imageUrl = variant.VariantImages?
                    .OrderBy(i => i.SortOrder)
                    .Select(i => !string.IsNullOrWhiteSpace(i.Url) ? i.Url : i.Path)
                    .FirstOrDefault(url => !string.IsNullOrWhiteSpace(url))
                    ?? string.Empty;

                item = new CartItem
                {
                    CartID = cart.ID,
                    ProductVariantID = productVariantId,
                    Name = variant.Product?.ProductName ?? variant.VariantName ?? $"Variant #{productVariantId}",
                    OptionSummary = variant.VariantName ?? string.Empty,
                    ImageUrl = imageUrl,
                    UnitPrice = unitPrice,
                    Quantity = quantity,
                    CreatedAt = now,
                    IsSelected = true
                };
                await _cartItemRepo.AddAsync(item, ct);
            }
            else
            {
                var newQuantity = item.Quantity + quantity;
                if (newQuantity > variant.Quantity)
                {
                    throw new InvalidOperationException($"Số lượng yêu cầu vượt tồn kho. Tồn kho hiện tại: {variant.Quantity}.");
                }
                item.Quantity = newQuantity;
            }

            await _cartTotalsService.RecalculateAsync(cart.ID, ct);
            await _cartItemRepo.SaveChangesAsync(ct);
            return cart.ID;
        }
    }
}
