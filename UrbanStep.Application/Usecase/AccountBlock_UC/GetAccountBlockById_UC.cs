using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.GetAccountBlock;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.AccountBlock_UC
{
    public sealed class GetAccountBlockById_UC
    {
        private readonly IRepository<AccountBlock, int> _repo;

        public GetAccountBlockById_UC(IRepository<AccountBlock, int> repo)
        {
            _repo = repo;
        }

        public async Task<AccountBlockOutputDTO> HandleAsync(GetAccountBlockByID_InputDTO input, CancellationToken ct = default)
        {
            if (input.BlockId <= 0) throw new ArgumentException("BlockId không hợp lệ.");

            var entity = await _repo.GetByIdAsync(input.BlockId, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy AccountBlock với BlockId = {input.BlockId}");

            return entity.ToResult();
        }
    }
}
