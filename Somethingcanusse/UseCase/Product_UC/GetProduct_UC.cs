using UrbanStep.Application.Interface.Product_Interface;
using UrbanStep.Application.UseCaseDTO.Product_DTO;
using UrbanStep.Application.UseCaseDTO.Product_DTO.GetByID;

namespace UrbanStep.Application.UseCase.Product_UC
{
    public class GetProduct_UC
    {
        private readonly IProductRespository _repo;

        public GetProduct_UC(IProductRespository repo) => _repo = repo;

        public async Task<ProductOutputDTOcs?> HandleAsync(ProductGetByIDInput input, CancellationToken ct = default)
        {
            var entity = await _repo.GetProduct(input.productID, ct);
            if (entity is null) return null;
            return entity.ToResult();
        }
    }
}