namespace UrbanStep.Domain.Entity.EAccount.Interface
{
    public interface IAccountCreationStrategy
    {
        LoginMethodName ProviderName { get; }
        Account CreateAccount(string? email, int idRole);
    }
}
