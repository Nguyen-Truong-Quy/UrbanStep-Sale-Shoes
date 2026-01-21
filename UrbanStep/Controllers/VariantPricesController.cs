using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getVariantPriceById;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.UpdateVariantPrice;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.DeleteVariantPrice;
using UrbanStep.Application.Usecase.VariantPrice_UC;

namespace UrbanStep.API.Controllers
{
    [ApiController]
    [Route("api/variant-prices")]
    public sealed class VariantPricesController : ControllerBase
    {
        // 1) CREATE
        // POST: /api/variant-prices
        [HttpPost]
        [ProducesResponseType(typeof(VariantPriceOutputDTO), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(
            [FromServices] CreateVariantPrice_UC uc,
            [FromBody] VariantPriceInputDTO input,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            // Location header trỏ về GET by id
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // 2) READ BY ID
        // GET: /api/variant-prices/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(VariantPriceOutputDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            [FromServices] GetVariantPriceById_UC uc,
            int id,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new getVariantPriceById_Input(id), ct);
            return result is null ? NotFound(new { message = $"VariantPrice id={id} không tồn tại." }) : Ok(result);
        }

        // 3) READ “LATEST PRICE” BY VARIANT ID
        // GET: /api/variant-prices/by-variant/{variantId}/latest
        [HttpGet("by-variant/{variantId:int}/latest")]
        [ProducesResponseType(typeof(variantGetPriceByVariantID_Output), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestByVariantId(
            [FromServices] GetPriceByVariantId_UC uc,
            int variantId,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(variantId, ct);
            return result is null
                ? NotFound(new { message = $"Không tìm thấy giá cho VariantId={variantId}." })
                : Ok(result);
        }

        // 4) UPDATE (theo UC của bạn: update “bản ghi mới nhất” theo VariantId + Currency)
        // PUT: /api/variant-prices
        [HttpPut]
        [ProducesResponseType(typeof(VariantPriceOutputDTO), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(
            [FromServices] UpdateVariantPrice_UC uc,
            [FromBody] UpdateVariantPriceInput input,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            return Ok(result);
        }

        // 5) DELETE BY ID
        // DELETE: /api/variant-prices/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(
            [FromServices] DeleteVariantPriceById_UC uc,
            int id,
            CancellationToken ct)
        {
            await uc.HandleAsync(new DeleteVariantPricebyID_Input(id), ct);
            return NoContent();
        }

        // (OPTION) LIST
        // Hiện bạn CHƯA có UseCase GetAll/List, nên endpoint này để placeholder.
        // GET: /api/variant-prices
        //[HttpGet]
        //public async Task<IActionResult> GetAll(...) => ...
    }
}
