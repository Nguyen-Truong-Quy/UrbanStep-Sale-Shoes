using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO;
using UrbanStep.Application.UseCaseDTO.VariantPrice_DTO.VariantPriceInput_Output;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.UseCase.VariantPrice_UC
{
    public class DeleteVariantPrice_UC
    {
        private readonly IRespository<VariantPrice> respository;
        private readonly IUnitOfWorkApplication unitOfWorkApplication;

        public DeleteVariantPrice_UC(IRespository<VariantPrice> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<VariantPriceOutputDTO?> HandleAsync(int id, CancellationToken ct)
        {
            VariantPrice entity = await respository.GetByIdAsync(id);

            if (entity == null)
            {
                return null;
            }

            respository.Remove(entity);
            await unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
