using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.UseCaseDTO.Account_DTO.RegisterDTO
{
    public record RegisterOutputDTO
    (
         int AccountID,

         string UserName,

         string address,

        string? phone,

        string? Description_User,

        DateTime? Date
    );
}
