using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.AccountBlock_DTO;
using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Usecase.AccountBlock_UC
{
    public sealed class CreateAccountBlock_UC
    {
        private readonly IRepository<AccountBlock, int> _repo;

        public CreateAccountBlock_UC(IRepository<AccountBlock, int> repo)
        {
            _repo = repo;
        }

        public async Task<AccountBlockOutputDTO> HandleAsync(AccountBlockInputDTO input, CancellationToken ct = default)
        {
            if (input.IDAccount <= 0) throw new ArgumentException("IDAccount không hợp lệ.");
            if (string.IsNullOrWhiteSpace(input.ReasonBlock)) throw new ArgumentException("ReasonBlock là bắt buộc.");

            var fromUtc = DateTime.SpecifyKind(input.BlockFromUtc, DateTimeKind.Utc);
            DateTime? toUtc = input.BlockToUtc.HasValue
                ? DateTime.SpecifyKind(input.BlockToUtc.Value, DateTimeKind.Utc)
                : null;

            if (toUtc.HasValue && toUtc.Value <= fromUtc)
                throw new ArgumentException("BlockToUtc phải lớn hơn BlockFromUtc.");

            // Optional: nếu muốn chặn tạo block trùng thời gian cho cùng account, bạn có thể thêm check overlap ở đây.

            var entity = input.ToEntity(); // mapping đã chuẩn hóa kind + gọi AccountBlock.Create() :contentReference[oaicite:6]{index=6}
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return entity.ToResult(); // mapping tính IsActiveNowUtc theo đồng hồ :contentReference[oaicite:7]{index=7}
        }
    }
}
