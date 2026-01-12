using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO.UpdateAccountBlock;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.AccountBlock_UC
{
    public sealed class UpdateAccountBlock_UC
    {
        private readonly IRepository<AccountBlock, int> _repo;

        public UpdateAccountBlock_UC(IRepository<AccountBlock, int> repo)
        {
            _repo = repo;
        }

        public async Task<AccountBlockOutputDTO> HandleAsync(int blockId, UpdateAccountBlock_DTO input, CancellationToken ct = default)
        {
            if (blockId <= 0) throw new ArgumentException("blockId không hợp lệ.");
            if (input.AccountID <= 0) throw new ArgumentException("AccountID không hợp lệ.");

            var fromUtc = DateTime.SpecifyKind(input.BlockFromUtc, DateTimeKind.Utc);
            DateTime? toUtc = input.BlockToUtc.HasValue
                ? DateTime.SpecifyKind(input.BlockToUtc.Value, DateTimeKind.Utc)
                : null;

            if (toUtc.HasValue && toUtc.Value <= fromUtc)
                throw new ArgumentException("BlockToUtc phải lớn hơn BlockFromUtc.");

            var entity = await _repo.Query(asNoTracking: false)
                .FirstOrDefaultAsync(x => x.BlockId == blockId, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Không tìm thấy AccountBlock với BlockId = {blockId}");

            // Update fields
            entity.IDAccount = input.AccountID;
            entity.BlockFromUtc = fromUtc;
            entity.BlockToUtc = toUtc;
            entity.ReasonBlock = input.ReasonBlock?.Trim() ?? string.Empty;

            // Nếu domain có hàm cập nhật IsBlock theo thời gian, hãy gọi ở đây (nếu có):
            // entity.UpdateStatusByTime();

            _repo.Update(entity);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
