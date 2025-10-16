using ChromaWave.Data;
using ChromaWave.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ChromaWave.Services
{
    public class JwtService : BaseService
    {
        private readonly string _key;
        private readonly string _issuer;
        private readonly string _audience;
        public JwtService(IConfiguration configuration, AppDbContext dbContext) : base(dbContext)
        {
            _key = configuration["Jwt:Key"] ?? throw new ArgumentNullException("Jwt:Key 未設定");
            _issuer = configuration["Jwt:Issuer"] ?? throw new ArgumentNullException("Jwt:Issuer 未設定");
            _audience = configuration["Jwt:Audience"] ?? throw new ArgumentNullException("Jwt:Audience 未設定");
        }

        public string GenerateToken(string userId, string username, string role,int expireMinutes = 60)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId), // 使用者 ID
                new Claim(JwtRegisteredClaimNames.UniqueName, username), // 使用者名稱
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Token 唯一 ID
                new Claim(ClaimTypes.Role, role) // 使用者角色
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                //expires: DateTime.UtcNow.AddSeconds(10),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<User?> GetUserByJwt(string jwtToken)
        {
            if (string.IsNullOrWhiteSpace(jwtToken))
                return null;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var token = handler.ReadJwtToken(jwtToken);

                // 找出 sub claim (使用者 ID)
                var userIdClaim = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);
                if (userIdClaim == null)
                    return null;

                // 假設 User.Id 是 string 型別，若是 int 請做轉換
                var userId = Convert.ToInt32(userIdClaim.Value);

                // 從資料庫取得使用者
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
                return user;
            }
            catch
            {
                return null;
            }
        }
        public static string GenerateSecureToken(int size = 32)
        {
            var randomNumber = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }
            return Convert.ToBase64String(randomNumber);
        }
    }
}
