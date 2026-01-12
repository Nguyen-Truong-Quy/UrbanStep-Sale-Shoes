using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Domain.Entity.ECategory;

namespace UrbanStep.Application.Usecase.Category_UC
{
    public sealed class DeleteCategory_UC
    {
        private readonly IRepository<Accessories, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public DeleteCategory_UC(IRepository<Accessories, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task HandleAsync(long id, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null) throw new KeyNotFoundException($"Category id={id} không tồn tại.");

            _repo.Remove(entity);
            await _uow.SaveChangesAsync(ct);
        }
    }
}
