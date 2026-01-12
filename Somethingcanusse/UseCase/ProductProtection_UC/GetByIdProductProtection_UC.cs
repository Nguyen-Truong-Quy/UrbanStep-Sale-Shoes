using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductOverView_DTO;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO.GetByIdDTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductProtection_UC
{
    public class GetByIdProductProtection_UC
    {
        private IRespository<ProductProtection> _repo;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public GetByIdProductProtection_UC(IRespository<ProductProtection> productProtectionOverView,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repo   = productProtectionOverView;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductProtectionOutput?> HandleAsync(ProductProtectionGetByIDInput input, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(input.ProtectionProductId, ct);

            if (entity == null) return null;

            return entity.ToResult();
        }
    }
}
