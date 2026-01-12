using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.ProductVariant_UC;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.GetByIdDTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.UpdateDTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.DeleteDTO_ProductVariant;

namespace UrbanStep.API.Controllers
{
    [ApiController]
    [Route("api/product-variants")]
    public class ProductVariantController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromServices] CreateProductVariant_UC uc,
            [FromBody] ProductVariantInput input,
            CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(input, ct);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        // GET /api/product-variants?productId=123
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllProductVariants_UC uc,
            [FromQuery] long? productId,
            CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(productId, ct);
                return Ok(result);
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromServices] GetByIdProductVariant_UC uc,
            [FromRoute] int id,
            CancellationToken ct)
        {
            try
            {
                var result = await uc.HandleAsync(new GetById_ProductVariant_DTOcs(id), ct);
                return result is null ? NotFound() : Ok(result);
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromServices] UpdateProductVariant_UC uc,
            [FromRoute] int id,
            [FromBody] UpdateDTO_ProductVariant body,
            CancellationToken ct)
        {
            // đảm bảo route id khớp body.Id để tránh update nhầm
            if (body.Id != id) return BadRequest(new { message = "Id mismatch." });

            try
            {
                var result = await uc.HandleAsync(body, ct);
                return Ok(result);
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromServices] DeleteProductVariant_UC uc,
            [FromRoute] int id,
            CancellationToken ct)
        {
            try
            {
                await uc.HandleAsync(new ProductVariantDelete_DTO(id), ct);
                return NoContent();
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }
    }
}
