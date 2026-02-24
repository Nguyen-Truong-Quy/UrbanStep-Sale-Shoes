using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Common.User;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Domain.Entity.ECart;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Cart_UC.AddToCart_UC
{
    public class AddToCart_UC
    {
        private readonly IRepository<Cart, int> _cartRepo;
        private readonly IRepository<CartItem, int> _cartItemRepo;
        private readonly IRepository<ProductVariant, int> _variantRepo;
        private readonly ICurrentUser _currentUser;

        public AddToCart_UC(
            IRepository<Cart, int> cartRepo,
            IRepository<CartItem, int> cartItemRepo,
            IRepository<ProductVariant, int> variantRepo,
            ICurrentUser currentUser)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _variantRepo = variantRepo;
            _currentUser = currentUser;
        }

        public async Task<int> ExecuteAsync(int productVariantId, int quantity, CancellationToken ct = default)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be > 0");

            var userId = _currentUser.UserId;

            var variantExists = await _variantRepo.AnyAsync(v => v.Id == productVariantId, ct);

            if (!variantExists) throw new KeyNotFoundException("Product variant not found");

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
                item = new CartItem
                {
                    CartID = cart.ID,
                    ProductVariantID = productVariantId,
                    Quantity = quantity,
                    IsSelected = true
                };
                await _cartItemRepo.AddAsync(item, ct);
            }
            else
            {
                item.Quantity += quantity;
            }

            await _cartItemRepo.SaveChangesAsync(ct);
            return cart.ID;
        }
    }
}
