using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.DeleteAccountBlock;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.GetAccountBlock;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.UpdateAccountBlock;
using UrbanStep.Application.Usecase.AccountBlock_UC;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/account-blocks")]
    public sealed class AccountBlocksController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllAccountBlocks_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromRoute] int id,
            [FromServices] GetAccountBlockById_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new GetAccountBlockByID_InputDTO(id), ct);
            return Ok(result);
        }

        [HttpGet("by-account/{accountId:int}")]
        public async Task<IActionResult> GetByAccountId(
            [FromRoute] int accountId,
            [FromServices] GetAccountBlocksByAccountId_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(accountId, ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] AccountBlockInputDTO input,
            [FromServices] CreateAccountBlock_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.BlockId }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateAccountBlock_DTO input,
            [FromServices] UpdateAccountBlock_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(id, input, ct);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteAccountBlock_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new DeleteAccountBlockInput_DTO(id), ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
