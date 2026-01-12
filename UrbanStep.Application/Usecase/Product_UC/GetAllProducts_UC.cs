using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Product_DTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Product_UC
{
    public sealed class GetAllProducts_UC
    {
        private readonly IRepository<Product, long> _repo;

        public GetAllProducts_UC(IRepository<Product, long> repo)
        {
            _repo = repo;
        }

        public async Task<List<ProductOutputDTOcs>> HandleAsync(CancellationToken ct = default)
        {
            var list = await _repo.Query(asNoTracking: true).ToListAsync(ct);
            return list.Select(x => x.ToResult()).ToList();
        }
    }
}
