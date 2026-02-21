using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO.ResetPassword_DTO
{
    public sealed record ResetPasswordDto(string Email, string Otp, string NewPassword);
}
