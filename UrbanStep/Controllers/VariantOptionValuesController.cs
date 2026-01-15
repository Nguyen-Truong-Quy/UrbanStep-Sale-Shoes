using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.DeleteVariantOptionValue;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.getVariantOptionValue;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.UpdateVariantOptionalValue;
using UrbanStep.Application.Usecase.VariantOptionValue_UC;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/variant-option-values")]
    public sealed class VariantOptionValuesController : ControllerBase
    {
        // GET: api/variant-option-values/by-variant/5
        [HttpGet("by-variant/{variantId:int}")]
        public async Task<IActionResult> GetByVariantId(
            [FromRoute] int variantId,
            [FromServices] GetVariantOptionValuesByVariantId_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(variantId, ct);
            return Ok(result);
        }

        // GET: api/variant-option-values/by-key?variantId=1&optionalValueId=2
        [HttpGet("by-key")]
        public async Task<IActionResult> GetByCompositeKey(
            [FromQuery] int variantId,
            [FromQuery] int optionalValueId,
            [FromServices] GetVariantOptionValueByCompositeKey_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new getVariantOptionValueByID_Input(variantId, optionalValueId), ct);
            return Ok(result);
        }

        // POST: api/variant-option-values
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] VariantOptionValueInput_DTO input,
            [FromServices] CreateVariantOptionValue_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            // CreatedAt trỏ về by-key
            return CreatedAtAction(nameof(GetByCompositeKey),
                new { variantId = result.VariantId, optionalValueId = result.OptionalValueId },
                result);
        }

        // PUT: api/variant-option-values/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateVariantId(
            [FromRoute] int id,
            [FromBody] int variantId,
            [FromServices] UpdateVariantOptionValueById_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new UpdateVariantOptionValueById_Input(id, variantId), ct);
            return Ok(result);
        }

        // DELETE: api/variant-option-values/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteVariantOptionValueById_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new DeleteVariantOptionalValue_Input(id), ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
