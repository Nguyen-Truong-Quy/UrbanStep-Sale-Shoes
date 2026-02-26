using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Common.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Product_DTO.DeleteProduct;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Product_UC
{
    public sealed class PermanentDeleteProduct_UC
    {
        private readonly IRepository<Product, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public PermanentDeleteProduct_UC(IRepository<Product, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<bool> HandleAsync(DeleteProductInput input, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(input.ProductID, ct);
            if (entity is null) return false;

            // Only allow hard delete for products already soft-deleted/inactive.
            if (entity.Status != ProductStatus.Inactive)
                throw new InvalidOperationException("Only inactive products can be permanently deleted.");

            if (!string.IsNullOrWhiteSpace(input.RowVersionBase64))
            {
                var expected = Convert.FromBase64String(input.RowVersionBase64);
                var current = entity.RowVersion ?? Array.Empty<byte>();
                if (!current.SequenceEqual(expected))
                    throw new InvalidOperationException("RowVersion mismatch.");
            }

            _repo.Remove(entity);
            await _uow.SaveChangesAsync(ct);
            return true;
        }
    }
}
