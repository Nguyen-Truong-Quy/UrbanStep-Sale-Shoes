using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.UseCaseDTO.Customer_DTO.UpdateCustomerDTO
{
    public sealed record  InputUpdateCustomerDTO
    (
      string? IMG ,
      string Name ,
      string? Description ,
      string? sdt,
      string address,
      DateTime Date ,
      CustomerRank? Rank
    );
}
