using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Interface.Authentication
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(Account account);
    }
}
