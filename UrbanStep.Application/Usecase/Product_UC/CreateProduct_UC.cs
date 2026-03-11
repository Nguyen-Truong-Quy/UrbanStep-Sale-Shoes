using UrbanStep.Application.Abstractions.Logging;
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
        private readonly IAppLogger<CreateProduct_UC> _logger;

        public CreateProduct_UC(
            IRepository<Product, long> repo,
            IUnitOfWorkApplication uow,
            IAppLogger<CreateProduct_UC> logger)
        {
            _repo = repo;
            _uow = uow;
            _logger = logger;
        }

        public async Task<ProductOutputDTOcs> HandleAsync(ProductDTOInput input, CancellationToken ct = default)
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object?>
            {
                ["module"] = "Product",
                ["useCase"] = nameof(CreateProduct_UC),
                ["accessoriesId"] = input.AccessoriesID
            });

            _logger.LogInformation("Create product started.");

            try
            {
                var entity = input.ToEnity();
                await _repo.AddAsync(entity, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Create product succeeded. ProductId={ProductId}", entity.ProductID);
                return entity.ToResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create product failed unexpectedly.");
                throw;
            }
        }
    }
}
