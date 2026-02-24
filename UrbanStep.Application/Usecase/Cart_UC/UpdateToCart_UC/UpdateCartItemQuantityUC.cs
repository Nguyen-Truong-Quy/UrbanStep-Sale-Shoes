using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Application.Common.User;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.UseCaseDTO.CartDTO.UpdateQTY_DTO;
using UrbanStep.Domain.Entity.ECart;

namespace UrbanStep.Application.Usecase.Cart_UC.UpdateToCart_UC
{
    public class UpdateCartItemQuantityUC
    {
        private readonly IRepository<Cart, int> _cartRepo;
        private readonly IRepository<CartItem, int> _cartItemRepo;
        private readonly ICurrentUser _currentUser;

        public UpdateCartItemQuantityUC(
            IRepository<Cart, int> cartRepo,
            IRepository<CartItem, int> cartItemRepo,
            ICurrentUser currentUser)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _currentUser = currentUser;
        }

        public async Task ExecuteAsync(int itemId, UpdateQtyDto updateQtyDto, CancellationToken ct = default)
        {
            if (updateQtyDto.quantity <= 0) throw new ArgumentException("Quantity must be > 0");

            var userId = _currentUser.UserId;

            var item = await _cartItemRepo.Query(asNoTracking: false)
                .Join(_cartRepo.Query(),
                    i => i.CartID,
                    c => c.ID,
                    (i, c) => new { i, c })
                .Where(x => x.c.UserID == userId && x.c.Status == 0 && x.i.ID == itemId)
                .Select(x => x.i)
                .FirstOrDefaultAsync(ct);

            if (item is null) throw new KeyNotFoundException("Cart item not found");

            item.Quantity = updateQtyDto.quantity;

            item.Cart.RecalculateTotals();

            await _cartItemRepo.SaveChangesAsync(ct);
        }
    }
}
