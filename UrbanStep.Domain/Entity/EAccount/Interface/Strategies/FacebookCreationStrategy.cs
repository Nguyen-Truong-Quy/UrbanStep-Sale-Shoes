namespace UrbanStep.Domain.Entity.EAccount.Interface.Strategies
{
    public class FacebookCreationStrategy : IAccountCreationStrategy
    {
        public LoginMethodName ProviderName => LoginMethodName.Facebook;

        public Account CreateAccount(string? email, int idRole)
        {
            return new Account
            {
                Email = email,
                IDRole = idRole,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
