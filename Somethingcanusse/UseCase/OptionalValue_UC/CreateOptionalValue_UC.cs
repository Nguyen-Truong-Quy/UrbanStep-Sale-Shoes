using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalValue_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.UseCase.OptionalValue_UC
{
    public class CreateOptionalValue_UC
    {
        private IRespository<OptionalValue> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public CreateOptionalValue_UC(IRespository<OptionalValue> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<OptionalValueOutput?> HandleAsync(OptionalValueInput input, CancellationToken ct)
        {
            OptionalValue entity = input.ToEnity();

            await respository.AddAsync(entity, ct);

            await unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
