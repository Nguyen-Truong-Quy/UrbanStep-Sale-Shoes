namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class FacebookCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Facebook;

        public Account CreateAccount(string username, string? email, string? pass, int idRole, string? externalId)
        {
            return new Account
            {
                username = email,        
                Email = email,
                Pass = null,
                GoogleId = externalId,
                AuthProvider = LoginMethodName.Google,
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
