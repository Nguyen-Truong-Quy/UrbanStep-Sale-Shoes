using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Cần cái này để dùng .Include()
using System.Security.Claims; // Cần cái này để lấy User ID từ Token
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.VariantPrice_UC;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.DeleteVariantPrice;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getAllPrice_ByVariantId;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.getVariantPriceById;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.UpdateVariantPrice;
using UrbanStep.Domain.Entity.ECustomer; // Cần Enum CustomerRank

namespace UrbanStep.API.Controllers
{
    [ApiController]
    [Route("api/variant-prices")]
    public sealed class VariantPricesController : ControllerBase
    {
        // 1) CREATE
        [HttpPost]
        [ProducesResponseType(typeof(VariantPriceOutputDTO), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(
            [FromServices] CreateVariantPrice_UC uc,
            [FromBody] VariantPriceInputDTO input,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // 2) READ BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromServices] GetVariantPriceById_UC uc,
            int id,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new getVariantPriceById_Input(id), ct);
            return result is null
                ? NotFound(new { message = $"VariantPrice id={id} không tồn tại." })
                : Ok(result);
        }

        // 3) GET CALCULATED PRICE THEO RANK ACCOUNT
        // GET /api/variant-prices/{id}/calculate?accountId=123 | ?rank=2
        [HttpGet("{id:int}/calculate")]
        public async Task<IActionResult> GetCalculatedPrice(
            [FromServices] GetPriceByVariantId_UC uc,
            [FromServices] IRepository<Customer, int> customerRepo,
            int id,
            [FromQuery] int? accountId,
            [FromQuery] int? rank,
            CancellationToken ct = default)
        {
            try
            {
                CustomerRank currentRank = CustomerRank.Standard;

                // Ưu tiên rank truyền vào để preview nhanh từ FE
                if (rank.HasValue && Enum.IsDefined(typeof(CustomerRank), rank.Value))
                {
                    currentRank = (CustomerRank)rank.Value;
                }
                else
                {
                    int? resolvedAccountId = accountId;

                    if (!resolvedAccountId.HasValue && User.Identity?.IsAuthenticated == true)
                    {
                        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        if (int.TryParse(userIdString, out int userId))
                            resolvedAccountId = userId;
                    }

                    if (resolvedAccountId.HasValue)
                    {
                        var customer = await customerRepo.Query(asNoTracking: true)
                            .FirstOrDefaultAsync(x => x.IDAccount == resolvedAccountId.Value, ct);

                        if (customer != null)
                            currentRank = customer.Rank;
                    }
                }

                var finalPrice = await uc.HandleAsync(id, currentRank, ct);

                return Ok(new
                {
                    variantPriceId = id,
                    price = finalPrice,
                    appliedRank = currentRank.ToString(),
                    discountRate = currentRank switch
                    {
                        CustomerRank.Silver => 0.03m,
                        CustomerRank.Gold => 0.07m,
                        CustomerRank.Diamond => 0.10m,
                        _ => 0m
                    }
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // 4) UPDATE
        [HttpPut]
        public async Task<IActionResult> Update(
            [FromServices] UpdateVariantPrice_UC uc,
            [FromBody] UpdateVariantPriceInput input,
            CancellationToken ct)
        {
            await uc.HandleAsync(input, ct);
            return Ok(new { message = "Cập nhật thành công" });
        }

        // 5) DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromServices] DeleteVariantPriceById_UC uc,
            int id,
            CancellationToken ct)
        {
            await uc.HandleAsync(new DeleteVariantPricebyID_Input(id), ct);
            return NoContent();
        }
        // 6) GET HISTORY (Lấy danh sách giá)
        [HttpGet]
        public async Task<IActionResult> GetAllByVariantId(
          [FromServices] GetAllPriceByVariantId_UC uc,
          [FromQuery] int variantId, 
          CancellationToken ct)
        {
            try
            {
                if (variantId <= 0)
                    return BadRequest(new { message = "Vui lòng cung cấp variantId hợp lệ." });

                var result = await uc.HandleAsync(new getAll_VariantPrice_ByVariantId(variantId), ct);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
