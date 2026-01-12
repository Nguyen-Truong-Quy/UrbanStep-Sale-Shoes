// UrbanStep.Application/UseCase/AccountBlock_UC/GetAccountBlockById_UC.cs
using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.GetAccountBlock;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.UseCase.AccountBlock_UC
{
    public class GetAccountBlockById_UC
    {
        private readonly IRespository<AccountBlock> _repo;
        public GetAccountBlockById_UC(IRespository<AccountBlock> repo) => _repo = repo;

        public async Task<AccountBlockOutputDTO?> HandleAsync(GetAccountBlockByID_InputDTO input, CancellationToken ct)
        {
            var e = await _repo.GetByIdAsync(input.BlockId, ct);
            return e?.ToResult();
        }
    }
}
