using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Product_DTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Product_UC
{
    public sealed class CreateProduct_UC
    {
        private readonly IRepository<Product, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public CreateProduct_UC(IRepository<Product, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<ProductOutputDTOcs> HandleAsync(ProductDTOInput input, CancellationToken ct = default)
        {
            var entity = input.ToEnity(); // bạn đã có mapping
            await _repo.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
