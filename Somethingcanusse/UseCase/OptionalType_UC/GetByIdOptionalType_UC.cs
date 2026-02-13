using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.GetByIdOptionalType_DTO;
using UrbanStep.Domain.Entity.EOptional;

namespace UrbanStep.Application.UseCase.OptionalType_UC
{
    public class GetByIdOptionalType_UC
    {
        private IRespository<OptionType> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public GetByIdOptionalType_UC(IRespository<OptionType> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<OptionalTypeOutput?> HandleAsync(GetByIdOptionalTypeInput input, CancellationToken ct)
        {
            OptionType entity = await respository.GetByIdAsync(input.OptionalTypeID,ct);

            if (entity == null)
            {
                return null;
            }

            return entity.ToResult();
        }
    }
}
