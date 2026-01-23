using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Provider_DTO;
using UrbanStep.Application.UseCaseDTO.Provider_DTO.Delete;
using UrbanStep.Domain.Entity.EProvider;

namespace UrbanStep.Application.Usecase.Provider_UC
{
    public sealed class DeleteProvider_UC
    {
        private readonly IRepository<Provider, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public DeleteProvider_UC(IRepository<Provider, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<bool> HandleAsync(ProviderDeleteInput input, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(input.ProviderID, ct);

            if (entity is null)
                throw new KeyNotFoundException($"Provider với ID = {input.ProviderID} không tồn tại.");

            _repo.Remove(entity);
            await _uow.SaveChangesAsync(ct);

            return true;
        }
    }
}
