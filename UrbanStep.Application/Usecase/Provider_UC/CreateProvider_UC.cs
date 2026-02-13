using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Provider_DTO;
using UrbanStep.Domain.Entity.EProvider;

namespace UrbanStep.Application.Usecase.Provider_UC
{
    public sealed class CreateProvider_UC
    {
        private readonly IRepository<Provider, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public CreateProvider_UC(IRepository<Provider, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<ProviderOutput> HandleAsync(ProviderInput input, CancellationToken ct = default)
        {
            var name = input.ProviderName.Trim();

            var exists = await _repo.Query()
                .AnyAsync(x => x.ProviderName == name, ct);

            if (exists) throw new InvalidOperationException("ProviderName đã tồn tại.");

            var entity = input.ToEnity(); // mapping bạn có sẵn
            await _repo.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
