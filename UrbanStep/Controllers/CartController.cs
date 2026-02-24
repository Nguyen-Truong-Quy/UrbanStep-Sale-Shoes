using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Cart_UC.AddToCart_UC;
using UrbanStep.Application.Usecase.Cart_UC.GetCart_UC;
using UrbanStep.Application.Usecase.Cart_UC.RemoveCart_UC;
using UrbanStep.Application.Usecase.Cart_UC.SelectorItemCart_UC;
using UrbanStep.Application.Usecase.Cart_UC.UpdateToCart_UC;
using UrbanStep.Application.UseCaseDTO.CartDTO.AddToCart_DTO;
using UrbanStep.Application.UseCaseDTO.CartDTO.UpdateQTY_DTO;

namespace UrbanStep.Controllers
{
    [Route("api/v1/cart")]
    [ApiController]
    public class CartController : ControllerBase
    {
        [HttpPost("items")]
        public async Task<IActionResult> AddToCart(AddToCartDto dto, [FromServices] AddToCart_UC uc, CancellationToken ct)
        {
            var cartId = await uc.ExecuteAsync(dto.ProductVariantId, dto.Quantity, ct);
            return Ok(new { cartId });
        }

        [HttpGet]
        public async Task<IActionResult> GetCart([FromServices] GetCart_UC uc, CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        [HttpPatch("items/{itemId:int}")]
        public async Task<IActionResult> UpdateQuantity(
            [FromRoute] int itemID,
            [FromBody] UpdateQtyDto dto,
            [FromServices] UpdateCartItemQuantityUC uc,
            CancellationToken ct)
        {
            await uc.ExecuteAsync(itemID, dto, ct);
            return NoContent();
        }

        [HttpDelete("items/{itemId:int}")]
        public async Task<IActionResult> RemoveItem(
            [FromRoute] int itemId,
            [FromServices] RemoveCartItemUC uc,
            CancellationToken ct)
        {
            await uc.ExecuteAsync(itemId, ct);
            return NoContent();
        }

        [HttpPatch("items/{itemId:int}/toggle")]
        public async Task<IActionResult> ToggleSelected(
            [FromRoute] int itemId,
            [FromServices] ToggleCartItemSelectedUC uc,
            CancellationToken ct)
        {
            var isSelected = await uc.ExecuteAsync(itemId, ct);
            return Ok(new { itemId, isSelected });
        }
    }
}
