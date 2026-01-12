using UrbanStep.Application.Interface.InterfaceCustomerRespo;
using UrbanStep.Domain.Entity.ECustomer;
using UrbanStep.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace UrbanStep.Infrastructure.Repositories.Customer_Respo
{
    public class CustomerRespo : ICustomerRespo
    {
        private AppDbContext db;

        public CustomerRespo(AppDbContext db)
        {
            this.db = db;
        }

        public Task<Customer?> GetCustomerByUserID(int userID, CancellationToken ct)
        {
            return db.Customers
               .AsNoTracking()
               .FirstOrDefaultAsync(c => c.IDAccount == userID, ct);    
        }
    }
}
