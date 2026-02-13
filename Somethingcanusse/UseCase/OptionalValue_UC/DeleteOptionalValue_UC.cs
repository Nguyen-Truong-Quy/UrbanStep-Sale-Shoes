using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO.DeleteOptionalValue_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.UseCase.OptionalValue_UC
{
    public class DeleteOptionalValue_UC
    {
        private IRespository<OptionalValue> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public DeleteOptionalValue_UC(IRespository<OptionalValue> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<OptionalValueOutput?> HandleAsync(DeleteOptionalValueInput input, CancellationToken ct)
        {
            OptionalValue entity = await respository.GetByIdAsync(input.Id,ct);

            if (entity == null) return null;

            respository.Remove(entity);

            await unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
