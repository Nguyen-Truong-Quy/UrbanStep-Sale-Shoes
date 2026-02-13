using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductOverView_DTO;
using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Application.UseCase.ProductOvetView_UC
{
    public class CreateProductOverView_UC
    {
        private IRespository<ProductOverview> _repoProductOverView;
        private IUnitOfWorkApplication _unitOfWorkApplication;

        public CreateProductOverView_UC(IRespository<ProductOverview> productOverView, 
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _repoProductOverView = productOverView;
            _unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductOverViewOutput> HandleAsync(ProductOverViewInput input,CancellationToken ct)
        {
            ProductOverview productOverView=input.ToEntity();

            await _repoProductOverView.AddAsync(productOverView, ct);

            await _unitOfWorkApplication.SaveChangesAsync();

            return productOverView.ToResult();
        }
    }
}
