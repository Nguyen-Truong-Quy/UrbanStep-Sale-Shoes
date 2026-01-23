using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanStep.Application.Usecase.Account_UC;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Application.UseCaseDTO.Account_DTO.DeleteAccount;
using UrbanStep.Application.UseCaseDTO.Account_DTO.GetAccountByID;
using UrbanStep.Application.UseCaseDTO.Account_DTO.GetAccountByRole;
using UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO;
using UrbanStep.Application.UseCaseDTO.Account_DTO.UpdateAccount;

namespace UrbanStep.Api.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    [Authorize(Roles = "Admin")]
    public sealed class AccountsController : ControllerBase
    {
     
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllAccounts_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            [FromRoute] int id,
            [FromServices] GetAccountById_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new getAccountByID(id), ct);
            return Ok(result);
        }

        [HttpGet("by-role/{roleId:int}")]
        public async Task<IActionResult> GetByRole(
            [FromRoute] int roleId,
            [FromServices] GetAccountsByRole_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(new GetAccountByRoleOutputDTO(roleId), ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] AccountDTOInput input,
            [FromServices] CreateAccount_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(input, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.IDAccount }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateAccountDTO input,
            [FromServices] UpdateAccount_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(id, input, ct);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            [FromServices] DeleteAccount_UC uc,
            CancellationToken ct)
        {
            var ok = await uc.HandleAsync(new DeleteAccountOutputDTO(id), ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
