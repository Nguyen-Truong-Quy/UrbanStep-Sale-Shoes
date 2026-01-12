using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.GetByIdDTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductVariant_UC
{
    public class GetByIdProductVariant_UC
    {
        private IRespository<ProductVariant> _repo;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public GetByIdProductVariant_UC(IRespository<ProductVariant> repo, 
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repo = repo;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductVariantOutput?> HandleAsync(GetById_ProductVariant_DTOcs input, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(input.id, ct);

            if (entity == null) return null;

            return entity.ToResult();
        }
    }
}




