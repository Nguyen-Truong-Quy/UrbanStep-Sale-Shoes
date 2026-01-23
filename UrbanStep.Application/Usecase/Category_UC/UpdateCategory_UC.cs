using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Category_DTO;
using UrbanStep.Application.UseCaseDTO.Category_DTO.Update;
using UrbanStep.Domain.Entity.ECategory;

namespace UrbanStep.Application.Usecase.Category_UC
{
    public sealed class UpdateCategory_UC
    {
        private readonly IRepository<Accessories, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public UpdateCategory_UC(IRepository<Accessories, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<CategoryOutput> HandleAsync(long id, CategoryUpdateInput input, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null) throw new KeyNotFoundException($"Category id={id} không tồn tại.");

            var name = input.name.Trim();

            var usedByOther = await _repo.Query()
                .AnyAsync(x => x.Name == name && x.AccessoriesID != id, ct);

            if (usedByOther) throw new InvalidOperationException("Category name đã tồn tại.");

            entity.Name = name;

            _repo.Update(entity);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
