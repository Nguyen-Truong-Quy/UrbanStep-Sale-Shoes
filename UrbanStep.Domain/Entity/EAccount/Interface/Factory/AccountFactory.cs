using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UrbanStep.Domain.Entity.EAccount.Interface.Strategies;

namespace UrbanStep.Domain.Entity.EAccount.Interface.Factory
{
    public class AccountFactory
    {
        private readonly Dictionary<LoginMethodName, IAccountCreationStrategy> _strategies;

        public AccountFactory()
        {
            _strategies = new Dictionary<LoginMethodName, IAccountCreationStrategy>();

            RegisterStrategy(new GoogleCreationStrategy());
            RegisterStrategy(new FacebookCreationStrategy());
            RegisterStrategy(new LocalCreationStrategy());
        }

        private void RegisterStrategy(IAccountCreationStrategy strategy)
        {
            _strategies[strategy.ProviderName] = strategy;
        }

        public Account Create(LoginMethodName provider, string email, string? pass, int idRole, string? externalId)
        {
            if (!_strategies.ContainsKey(provider))
            {
                throw new ArgumentException($"Provider '{provider}' chưa được hỗ trợ hoặc chưa đăng ký.");
            }

            return _strategies[provider].CreateAccount(email, pass, idRole, externalId);
        }
    }
}
