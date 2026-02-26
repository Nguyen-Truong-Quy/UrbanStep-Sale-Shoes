using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.NewFolder;
using UrbanStep.Application.UseCaseDTO.VariantImage.DeleteVariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImage.GetVariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImage.UpdateVariantImage;
using UrbanStep.Application.Usecase.VariantImage_UC;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/variant-images")]
    public sealed class VariantImagesController : ControllerBase
    {
        [HttpPost]
        [Consumes("multipart/form-data")] // 1. Báo hiệu API nhận file
        public async Task<IActionResult> Create(
             [FromForm] VariantImageInputDTO input, // 2. Đổi [FromBody] -> [FromForm]
             [FromServices] CreateVariantImage_UC uc,
             CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(input, ct);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromRoute] int id,
            [FromServices] GetVariantImageById_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new getVariantImagebyIDinput(id), ct);
            return Ok(result);
        }

        [HttpGet("by-variant/{variantId:int}")]
        public async Task<IActionResult> GetByVariantId(
            [FromRoute] int variantId,
            [FromServices] GetVariantImagesByVariantId_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(variantId, ct);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateVariantImageInput input,
            [FromServices] UpdateVariantImage_UC uc,
            CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(id, input, ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteVariantImage_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new DeleteVariantImageInput(id), ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
