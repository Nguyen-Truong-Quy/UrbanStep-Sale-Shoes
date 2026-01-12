using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductOverView_DTO;
using UrbanStep.Application.UseCaseDTO.ProductProtection_DTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductProtection_UC
{
    public class CreateProductProtection_UC
    {
        private IRespository<ProductProtection> _repoProductProtection;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public CreateProductProtection_UC(IRespository<ProductProtection> repoProductProtection,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repoProductProtection = repoProductProtection;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductProtectionOutput> HandleAsync(ProductProtectionInputcs input, CancellationToken ct)
        {
            ProductProtection productProtection = input.ToEnity();

            await _repoProductProtection.AddAsync(productProtection, ct);

            await _unitOfWorkApplication.SaveChangesAsync();

            return productProtection.ToResult();
        }
    }
}
