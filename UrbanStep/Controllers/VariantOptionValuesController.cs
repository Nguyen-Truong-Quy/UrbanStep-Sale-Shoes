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
        private readonly ILogger<VariantOptionValuesController> _logger;

        public VariantOptionValuesController(ILogger<VariantOptionValuesController> logger)
        {
            _logger = logger;
        }

        // GET: api/variant-option-values/by-variant/5
        [HttpGet("by-variant/{variantId:int}")]
        public async Task<IActionResult> GetByVariantId(
            [FromRoute] int variantId,
            [FromServices] GetVariantOptionValuesByVariantId_UC uc,
            CancellationToken ct)
        {
            _logger.LogInformation("GetByVariantId requested. VariantId={VariantId}", variantId);
            try
            {
                var result = await uc.HandleAsync(variantId, ct);
                _logger.LogInformation(
                    "GetByVariantId success. VariantId={VariantId}, Count={Count}",
                    variantId,
                    result?.Count ?? 0
                );
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "GetByVariantId bad request. VariantId={VariantId}", variantId);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByVariantId unexpected error. VariantId={VariantId}", variantId);
                return StatusCode(500, new { message = "Loi he thong khi tai danh sach VariantOptionValue." });
            }
        }

        // GET: api/variant-option-values/by-key?variantId=1&optionalValueId=2
        [HttpGet("by-key")]
        public async Task<IActionResult> GetByCompositeKey(
            [FromQuery] int variantId,
            [FromQuery] int optionalValueId,
            [FromServices] GetVariantOptionValueByCompositeKey_UC uc,
            CancellationToken ct)
        {
            _logger.LogInformation(
                "GetByCompositeKey requested. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                variantId,
                optionalValueId
            );
            try
            {
                var result = await uc.HandleAsync(new getVariantOptionValueByID_Input(variantId, optionalValueId), ct);
                _logger.LogInformation(
                    "GetByCompositeKey success. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    variantId,
                    optionalValueId
                );
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    ex,
                    "GetByCompositeKey bad request. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    variantId,
                    optionalValueId
                );
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(
                    ex,
                    "GetByCompositeKey not found. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    variantId,
                    optionalValueId
                );
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GetByCompositeKey unexpected error. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    variantId,
                    optionalValueId
                );
                return StatusCode(500, new { message = "Loi he thong khi tai VariantOptionValue theo khoa." });
            }
        }

        // POST: api/variant-option-values
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] VariantOptionValueInput_DTO input,
            [FromServices] CreateVariantOptionValue_UC uc,
            CancellationToken ct)
        {
            _logger.LogInformation(
                "Create requested. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                input?.VariantId,
                input?.OptionalValueId
            );
            try
            {
                var result = await uc.HandleAsync(input, ct);
                _logger.LogInformation(
                    "Create success. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    result.VariantId,
                    result.OptionalValueId
                );
                return CreatedAtAction(nameof(GetByCompositeKey),
                    new { variantId = result.VariantId, optionalValueId = result.OptionalValueId },
                    result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Create bad request. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    input?.VariantId,
                    input?.OptionalValueId
                );
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Create key not found. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    input?.VariantId,
                    input?.OptionalValueId
                );
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Create conflict. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    input?.VariantId,
                    input?.OptionalValueId
                );
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Create unexpected error. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    input?.VariantId,
                    input?.OptionalValueId
                );
                return StatusCode(500, new { message = "Loi he thong khi tao VariantOptionValue." });
            }
        }

        // PUT: api/variant-option-values/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateVariantId(
            [FromRoute] int id,
            [FromBody] int variantId,
            [FromServices] UpdateVariantOptionValueById_UC uc,
            CancellationToken ct)
        {
            _logger.LogInformation(
                "Update requested. Id={Id}, NewVariantId={NewVariantId}",
                id,
                variantId
            );
            try
            {
                var result = await uc.HandleAsync(new UpdateVariantOptionValueById_Input(id, variantId), ct);
                _logger.LogInformation(
                    "Update success. Id={Id}, NewVariantId={NewVariantId}, OptionalValueId={OptionalValueId}",
                    id,
                    result.VariantId,
                    result.OptionalValueId
                );
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Update bad request. Id={Id}, NewVariantId={NewVariantId}", id, variantId);
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Update not found. Id={Id}, NewVariantId={NewVariantId}", id, variantId);
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Update conflict. Id={Id}, NewVariantId={NewVariantId}", id, variantId);
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update unexpected error. Id={Id}, NewVariantId={NewVariantId}", id, variantId);
                return StatusCode(500, new { message = "Loi he thong khi cap nhat VariantOptionValue." });
            }
        }

        // DELETE: api/variant-option-values/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteVariantOptionValueById_UC uc,
            CancellationToken ct)
        {
            _logger.LogInformation("Delete by id requested. Id={Id}", id);
            try
            {
                var ok = await uc.HandleAsync(new DeleteVariantOptionalValue_Input(id), ct);
                _logger.LogInformation("Delete by id result. Id={Id}, Success={Success}", id, ok);
                return ok ? NoContent() : NotFound();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Delete by id bad request. Id={Id}", id);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete by id unexpected error. Id={Id}", id);
                return StatusCode(500, new { message = "Loi he thong khi xoa VariantOptionValue theo id." });
            }
        }

        // DELETE: api/variant-option-values/by-key?variantId=1&optionalValueId=2
        [HttpDelete("by-key")]
        public async Task<IActionResult> DeleteByCompositeKey(
            [FromQuery] int variantId,
            [FromQuery] int optionalValueId,
            [FromServices] DeleteVariantOptionValueByKey_UC uc,
            CancellationToken ct)
        {
            _logger.LogInformation(
                "Delete by key requested. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                variantId,
                optionalValueId
            );
            try
            {
                var ok = await uc.HandleAsync(
                    new DeleteVariantOptionalValueByKey_Input(variantId, optionalValueId),
                    ct
                );
                _logger.LogInformation(
                    "Delete by key result. VariantId={VariantId}, OptionalValueId={OptionalValueId}, Success={Success}",
                    variantId,
                    optionalValueId,
                    ok
                );
                return ok ? NoContent() : NotFound();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Delete by key bad request. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    variantId,
                    optionalValueId
                );
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Delete by key unexpected error. VariantId={VariantId}, OptionalValueId={OptionalValueId}",
                    variantId,
                    optionalValueId
                );
                return StatusCode(500, new { message = "Loi he thong khi xoa VariantOptionValue theo khoa." });
            }
        }
    }
}
