using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductVariant_DTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductVariant_UC
{
    public class CreateProductVariant_UC
    {
        private IRespository<ProductVariant> _Respository;
        private IUnitOfWorkApplication unitOfWorkApplication;

        public CreateProductVariant_UC(IRespository<ProductVariant> respository, IUnitOfWorkApplication unitOfWorkApplication)
        {
            _Respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductVariantOutput> HandleAsync(ProductVariantInput productVariantInput, CancellationToken ct)
        {
            var Enity = productVariantInput.ToEnity();  

            await _Respository.AddAsync(Enity, ct);

            await unitOfWorkApplication.SaveChangesAsync();

            return Enity.ToResult();
        }
    }
}
