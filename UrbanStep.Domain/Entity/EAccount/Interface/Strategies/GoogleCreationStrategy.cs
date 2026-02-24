namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class GoogleCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Google;

        public Account CreateAccount(string username, string? email, string? pass, int idRole, string? externalId)
        {
            return new Account
            {
                username = email,
                Email = email,
                Pass = null,
                FacebookId = externalId,
                AuthProvider = LoginMethodName.Facebook,
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
