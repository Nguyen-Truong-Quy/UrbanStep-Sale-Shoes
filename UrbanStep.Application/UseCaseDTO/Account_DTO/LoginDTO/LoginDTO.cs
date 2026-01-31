using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO
{
    public record LoginInputDTO(string Email, string Password);

   
    public record LoginOutputDTO(
        string AccessToken,
        string RefreshTokenRaw,
        DateTime RefreshExpiresAt,
        int AccountId,
        string Email,
        string RoleName
    );
}
