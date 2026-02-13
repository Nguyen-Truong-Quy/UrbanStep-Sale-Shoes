using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.VariantOptionValue_DTO.DeleteVariantOptionValue;
using UrbanStep.Domain.Entity.EVariant;

namespace UrbanStep.Application.UseCase.VariantOptionValue_UC
{
    public class DeleteVariantOptionValue_UC
    {
        private readonly IRespository<VariantOptionValue> _respository;
        private readonly IUnitOfWorkApplication _unitOfWork;

        public DeleteVariantOptionValue_UC(IRespository<VariantOptionValue> respository, IUnitOfWorkApplication unitOfWork)
        {
            _respository = respository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> HandleAsync(DeleteVariantOptionalValue_Input input, CancellationToken ct)
        {
            var entity = await _respository.GetByIdAsync(input.VariantOptionValue, ct);
            if (entity == null) return false;

            _respository.Remove(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return true;
        }
    }
}
