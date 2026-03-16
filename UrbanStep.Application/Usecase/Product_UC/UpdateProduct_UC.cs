using UrbanStep.Application.Abstractions.Logging;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Product_DTO;
using UrbanStep.Application.UseCaseDTO.Product_DTO.UpdateProduct;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Product_UC
{
    public sealed class UpdateProduct_UC
    {
        private readonly IRepository<Product, long> _repo;
        private readonly IUnitOfWorkApplication _uow;
        private readonly IAppLogger<UpdateProduct_UC> _logger;

        public UpdateProduct_UC(
            IRepository<Product, long> repo,
            IUnitOfWorkApplication uow,
            IAppLogger<UpdateProduct_UC> logger)
        {
            _repo = repo;
            _uow = uow;
            _logger = logger;
        }

        public async Task<ProductOutputDTOcs?> HandleAsync(UpdateProductInput input, CancellationToken ct = default)
        {
            using var scope = _logger.BeginScope(new Dictionary<string, object?>
            {
                ["module"] = "Product",
                ["useCase"] = nameof(UpdateProduct_UC),
                ["productId"] = input.ProductID
            });

            _logger.LogInformation("Update product started. ProductId={ProductId}", input.ProductID);

            try
            {
                var entity = await _repo.GetByIdAsync(input.ProductID, ct);

                if (entity is null)
                {
                    _logger.LogWarning(null, "Update product target not found. ProductId={ProductId}", input.ProductID);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(input.RowVersionBase64))
                    throw new InvalidOperationException("Thieu RowVersionBase64");

                var expected = Convert.FromBase64String(input.RowVersionBase64);
                var current = entity.RowVersion ?? Array.Empty<byte>();
                if (!current.SequenceEqual(expected))
                    throw new InvalidOperationException("Du lieu da bi thay doi (RowVersion mismatch).");

                entity.ApplyUpdate(input);
                _repo.Update(entity);

                await _uow.SaveChangesAsync(ct);
                _logger.LogInformation("Update product succeeded. ProductId={ProductId}", input.ProductID);
                return entity.ToResult();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Update product validation failed. ProductId={ProductId}", input.ProductID);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update product failed unexpectedly. ProductId={ProductId}", input.ProductID);
                throw;
            }
        }
    }
}
