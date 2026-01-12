using AutoMapper;
using UrbanStep.Application.UseCaseDTO.Account_DTO;
using UrbanStep.Application.UseCaseDTO.Customer_DTO;
using UrbanStep.Domain.Entity.EAccount;
using UrbanStep.Domain.Entity.ECustomer;
namespace UrbanStep.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            //Account
            CreateMap<Account, AccountOutputDTO2>();


            CreateMap<AccountDTOInput, Account>();


            //Customer

            CreateMap<CustomerInputDTO, Customer>(); 



            CreateMap<Customer,CustomerOutputDTO>();
        }
    }
}
