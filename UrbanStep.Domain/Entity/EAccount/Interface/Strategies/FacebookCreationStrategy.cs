namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class FacebookCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Facebook;

        public Account CreateAccount(string email, string? pass, int idRole, string externalId)
        {
            return new Account
            {
                Email = email,
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow,
                AuthProvider = LoginMethodName.Facebook,
                FacebookId = externalId, // Chỉ quan tâm FacebookId
                Pass = null
            };
        }
    }
}
