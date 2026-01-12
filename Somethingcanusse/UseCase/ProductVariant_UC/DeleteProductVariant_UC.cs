using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO.DeleteDTO_ProductVariant;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductVariant_UC
{
    public class DeleteProductVariant_UC
    {
        private IRespository<ProductVariant> _repo;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public DeleteProductVariant_UC(IRespository<ProductVariant> repo, 
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repo = repo;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductVariantOutput?> HandleAsync(ProductVariantDelete_DTO input,CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(input.Id, ct);
            if (entity == null) return null;

            _repo.Remove(entity);
            await _unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}







