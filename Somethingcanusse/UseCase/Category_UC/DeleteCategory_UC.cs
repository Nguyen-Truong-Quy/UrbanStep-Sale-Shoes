using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Category_DTO;
using UrbanStep.Application.UseCaseDTO.Provider_DTO;
using UrbanStep.Domain.Entity.ECategory;

namespace UrbanStep.Application.UseCase.Category_UC
{
    public class DeleteCategory_UC
    {
        private IRespository<Accessories> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        public DeleteCategory_UC(IRespository<Accessories> respository,
            IUnitOfWorkApplication unitOfWorkApplication)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
        }

        public async Task<CategoryOutput?> HandleAsync(CategoryOutput input, CancellationToken ct)
        {
            Accessories entity = await respository.GetByIdAsync(input.id,ct);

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
