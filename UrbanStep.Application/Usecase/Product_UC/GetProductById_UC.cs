using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Product_DTO;
using UrbanStep.Application.UseCaseDTO.Product_DTO.GetByID;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Product_UC
{
    public sealed class GetProductById_UC
    {
        private readonly IRepository<Product, long> _repo;

        public GetProductById_UC(IRepository<Product, long> repo)
        {
            _repo = repo;
        }

        public async Task<ProductOutputDTOcs?> HandleAsync(ProductGetByIDInput input, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(input.productID, ct);
            return entity?.ToResult();
        }
    }
}
