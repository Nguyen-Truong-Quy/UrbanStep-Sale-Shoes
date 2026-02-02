namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class LocalCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Local;

        public Account CreateAccount(string email, string? pass, int idRole, string? externalId)
        {
            return new Account
            {
                Email = email,
                Pass = pass, // Local bắt buộc phải có pass
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow,
                AuthProvider = LoginMethodName.Local
               
            };
        }
    }
}
