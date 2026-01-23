using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Provider_DTO;
using UrbanStep.Application.UseCaseDTO.Provider_DTO.Update;
using UrbanStep.Domain.Entity.EProvider;

namespace UrbanStep.Application.Usecase.Provider_UC
{
    public sealed class UpdateProvider_UC
    {
        private readonly IRepository<Provider, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public UpdateProvider_UC(IRepository<Provider, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<ProviderOutput?> HandleAsync(
              long providerId,
              ProviderUpdateInput input,
              CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(providerId, ct);
            if (entity is null)
                throw new KeyNotFoundException($"Provider {providerId} không tồn tại.");

            var name = input.ProviderName.Trim();

            var usedByOther = await _repo.Query()
                .AnyAsync(x => x.ProviderName == name && x.ProviderID != providerId, ct);

            if (usedByOther)
                throw new InvalidOperationException("ProviderName đã tồn tại.");

            entity.ProviderName = name;

            _repo.Update(entity);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }

    }
}
