using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Category_DTO;
using UrbanStep.Application.UseCaseDTO.VariantImage;
using UrbanStep.Application.UseCaseDTO.VariantImageDTO;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.UseCase.VariantImage_UC
{
    public class UpdateVariantImage_UC
    {
        private IRespository<VariantImage> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public UpdateVariantImage_UC(IRespository<VariantImage> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<VariantImageOutputDTO?> HandleAsync(VariantImageOutputDTO input, CancellationToken ct)
        {
            VariantImage entity = await respository.GetByIdAsync(input.Id);

            if (entity == null)
            {
                return null;
            }
            entity.VariantId = input.VariantId;
            entity.Url = input.Url;
            entity.DescriptionImg = input.DescriptionImg;
            entity.SortOrder = input.SortOrder;
         

            respository.Update(entity);

            await unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
