using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.Interface.Email
{
    public interface IResetPasswordUseCase
    {
        Task ResetAsync(string email, string otp, string newPassword, CancellationToken ct = default);
    }
}
