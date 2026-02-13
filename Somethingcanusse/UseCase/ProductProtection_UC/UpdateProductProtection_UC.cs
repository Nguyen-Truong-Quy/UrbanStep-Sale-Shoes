using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductOverView_DTO;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO.UpdateDTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductProtection_UC
{
    public class UpdateProductProtection_UC
    {
        private IRespository<ProductProtection> _repoProductProtection;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public UpdateProductProtection_UC(IRespository<ProductProtection> repoProductProtection,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repoProductProtection = repoProductProtection;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductProtectionOutput?> HandleAsync(ProductProtectionUpdateInput input, CancellationToken ct)
        {
            var entity = await _repoProductProtection.GetByIdAsync(input.ProtectionProductId, ct);

            if (entity == null) return null;

            entity.DateBuy = input.DateBuy;

            entity.DateEnd = input.DateEnd;

            _repoProductProtection.Update(entity);

            await _unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
