namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class GoogleCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Google;

        public Account CreateAccount(string email, string? pass, int idRole, string externalId)
        {
            return new Account
            {
                Email = email,
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow,
                AuthProvider = LoginMethodName.Google,
                GoogleId = externalId, // Chỉ quan tâm GoogleId
                Pass = null // Google thì không cần pass
            };
        }
    }
}
