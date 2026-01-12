using UrbanStep.Domain.Entity.ECustomer;

namespace UrbanStep.Application.Interface.InterfaceCustomerRespo
{
    public interface ICustomerRespo
    {
        Task<Customer> GetCustomerByUserID(int userID,CancellationToken ct);
    }
}
