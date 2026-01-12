using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Application.UseCaseDTO.Product_DTO.DeleteProduct;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.Usecase.Product_UC
{
    public sealed class DeleteProduct_UC
    {
        private readonly IRepository<Product, long> _repo;
        private readonly IUnitOfWorkApplication _uow;

        public DeleteProduct_UC(IRepository<Product, long> repo, IUnitOfWorkApplication uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<bool> HandleAsync(DeleteProductInput input, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(input.ProductID, ct);
            if (entity is null) return false;

            if (!string.IsNullOrWhiteSpace(input.RowVersionBase64))
            {
                var expected = Convert.FromBase64String(input.RowVersionBase64);
                var current = entity.RowVersion ?? Array.Empty<byte>();
                if (!current.SequenceEqual(expected))
                    throw new InvalidOperationException("Dữ liệu đã bị thay đổi (RowVersion mismatch).");
            }

            // Xoá mềm (tuỳ Domain của bạn)
            entity.Status = ProductStatus.Inactive; // đổi lại theo enum của bạn nếu khác

            _repo.Update(entity);
            await _uow.SaveChangesAsync(ct);

            return true;
        }
    }
}
