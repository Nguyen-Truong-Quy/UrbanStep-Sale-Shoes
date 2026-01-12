using UrbanStep.Application.Interface.InterFace_ProductOptionalType_Respository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.ProductOptionalType_DTO;
using UrbanStep.Application.UseCaseDTO.ProductOverView_DTO;

namespace UrbanStep.Application.UseCase.ProductOptionalType_UC
{
    public class GetByIdProductOptionalType_UC
    {
        private IProductOptionalTypeRespositorycs _respository;
        private IUnitOfWorkApplication unitOfWorkApplication;

        public GetByIdProductOptionalType_UC(IProductOptionalTypeRespositorycs respository, 
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            _respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<ProductOptionalTypeOutput?> HandleAsync(ProducyOptionalTypeInput input, CancellationToken ct)
        {
            var entity = await _respository.GetByTwoIdAsync(input.ProductId,input.OptionTypeId, ct);

            if (entity == null) return null;

            return entity.ToResult();
        }
    }
}
