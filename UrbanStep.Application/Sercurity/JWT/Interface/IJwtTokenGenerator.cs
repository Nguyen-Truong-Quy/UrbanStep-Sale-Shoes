using UrbanStep.Domain.Entity.EAccount;

namespace UrbanStep.Application.Sercurity.JWT.Interface
{
    public interface IJwtTokenGenerator
    {
        string Generate(Account account);
    }
}
