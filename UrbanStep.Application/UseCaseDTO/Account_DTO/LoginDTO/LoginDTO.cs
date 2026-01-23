using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO.LoginDTO
{
    public record LoginInputDTO(string Email, string Password);

   
    public record LoginOutputDTO(
        string Token,
        string RefreshToken,
        int IDAccount,
        string Email,
        string Role
        );
}
