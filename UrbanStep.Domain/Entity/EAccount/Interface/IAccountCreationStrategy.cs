namespace UrbanStep.Domain.Entity.EAccount.Interface
{
    public interface IAccountCreationStrategy
    {
        // Mỗi chiến thuật sẽ tự biết mình thuộc loại Enum nào
        LoginMethodName ProviderName { get; }

        // Hàm thực thi việc tạo Account
        Account CreateAccount(string username, string? email, string? pass, int idRole, string? externalId);
    }
}
