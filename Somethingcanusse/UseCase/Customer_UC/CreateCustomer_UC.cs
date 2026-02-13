using AutoMapper;
using UrbanStep.Application.Interface.InterfaceRespository;
using UrbanStep.Application.Interface.UnitOfWork;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
using UrbanStep.Domain.Entity.ECustomer;
using FluentValidation;

namespace UrbanStep.Application.UseCase.Customer_UC
{
    public class CreateCustomer_UC
    {
        private IRespository<Customer> respository;

        private IUnitOfWorkApplication unitOfWorkApplication;

        private readonly IValidator<CustomerInputDTO> _validator;

        private readonly IMapper mapper;

        public CreateCustomer_UC(IRespository<Customer> respository,
            IUnitOfWorkApplication unitOfWorkApplication,
            IValidator<CustomerInputDTO> validator,
            IMapper mapper)
        {
            this.respository = respository;
            this.unitOfWorkApplication = unitOfWorkApplication;
            this._validator = validator;
            this.mapper = mapper;
        }

        public async Task<CustomerOutputDTO?> HandleAsync(CustomerInputDTO input, CancellationToken ct)
        {
            await _validator.ValidateAndThrowAsync(input, ct);

            Customer entity = input.ToEntity(); 

            await respository.AddAsync(entity, ct);

            await unitOfWorkApplication.SaveChangesAsync(ct);

            return entity.ToResult();
        }
    }
}
