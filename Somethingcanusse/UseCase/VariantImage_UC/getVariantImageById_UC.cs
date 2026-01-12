using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Category_DTO;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.UseCase.VariantImage_UC
{
    public class getVariantImageById_UC
    {
        private IRespository<VariantImage> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public getVariantImageById_UC(IRespository<VariantImage> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<VariantImageOutputDTO?> HandleAsync(int id, CancellationToken ct)
        {
            VariantImage entity = await respository.GetByIdAsync(id, ct);

            if (entity == null)
            {
                return null;
            }

            return entity.ToResult(); // trả đúng OutputDTO
        }

    }
}
