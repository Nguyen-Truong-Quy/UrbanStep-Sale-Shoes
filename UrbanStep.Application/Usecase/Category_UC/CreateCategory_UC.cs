using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Category_DTO;
using UrbanStep.Domain.Entity.ECategory;

namespace UrbanStep.Application.Usecase.Category_UC
{
    public sealed class CreateCategory_UC
    {
        private readonly IRepository<Accessories, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public CreateCategory_UC(IRepository<Accessories, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<CategoryOutput> HandleAsync(CategoryInput input, CancellationToken ct = default)
        {
            var name = input.name.Trim();

            var exists = await _repo.Query()
                .AnyAsync(x => x.Name == name, ct);

            if (exists) throw new InvalidOperationException("Category name đã tồn tại.");

            var entity = input.ToEntity(); // mapping bạn có sẵn
            await _repo.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
