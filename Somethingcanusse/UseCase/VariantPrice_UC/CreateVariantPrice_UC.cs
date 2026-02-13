using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Provider_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.VariantPriceInput_Output;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.UseCase.VariantPrice_UC
{
    public class CreateVariantPrice_UC
    {
        private IRespository<VariantPrice> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public CreateVariantPrice_UC(IRespository<VariantPrice> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<VariantPriceOutputDTO?> HandleAsync(VariantPriceInputDTO input, CancellationToken ct)
        {
            VariantPrice entity = input.ToEnity();

            if (entity == null)
            {
                return null;
            }

            await respository.AddAsync(entity, ct);

            await unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }

    }
}