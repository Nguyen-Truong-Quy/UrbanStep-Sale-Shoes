namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class LocalCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Local;

        public Account CreateAccount(string username, string? email, string? pass, int idRole, string? externalId)
        {
            return new Account
            {
                username = username,
                Email = email,
                Pass = pass,
                AuthProvider = LoginMethodName.Local,
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
