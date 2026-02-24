using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace UrbanStep.Application.Common.User
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _http;
        public CurrentUser(IHttpContextAccessor http) => _http = http;

        public int UserId
        {
            get
            {
                var id =
                    _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? _http.HttpContext?.User?.FindFirstValue("sub");

                return int.Parse(id!);
            }
        }
    }
}
