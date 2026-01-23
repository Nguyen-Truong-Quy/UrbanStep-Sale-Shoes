using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UrbanStep.Application.Interface.Authentication;
using UrbanStep.Domain.Entity.EAccount;
using Microsoft.Extensions.Options;

namespace UrbanStep.Infrastructure.Authentication
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly JwtOptions _jwtOptions;

        public JwtTokenGenerator(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }

        public string GenerateToken(Account account)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtOptions.SecretKey);

            // 1. LẤY TÊN ROLE TỪ OBJECT ACCOUNT
            // Nếu account.Role bị null (do quên Include), ta gán tạm "Customer" để không lỗi
            string roleName = account.Role?.TenRole ?? "Customer";

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, account.IDAccount.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, account.Email),
                
                // 2. QUAN TRỌNG: Gán Tên Role vào ClaimTypes.Role
                // Token sẽ chứa: "role": "Admin" hoặc "role": "Customer"
                new Claim(ClaimTypes.Role, roleName)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(60), // Hết hạn sau 60p
                Issuer = _jwtOptions.Issuer,
                Audience = _jwtOptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}