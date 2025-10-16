using ChromaWave.Data;
using ChromaWave.Models;
using Konscious.Security.Cryptography;  // Argon2 命名空間
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ChromaWave.Services
{
    public class AccountService : BaseService
    {
        protected readonly JwtService _jwtService;
        public AccountService(JwtService jwtService, AppDbContext dbContext) : base(dbContext)
        {
            _jwtService = jwtService;
        }
        private async Task<string> ComputeArgon2HashAsync(string password, byte[] salt)
        {
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 8, // CPU 核心數（可依環境調整）
                Iterations = 4,          // 計算迭代次數（建議至少2以上）
                MemorySize = 1024 * 64   // 使用記憶體大小 (KB)，這裡是 64MB
            };

            byte[] hashBytes = await argon2.GetBytesAsync(32); // 產生 32 bytes 雜湊值

            return Convert.ToBase64String(hashBytes);
        }
        public async Task<(bool LoginSuccess, string Jwt)> LoginAsync(string username, string password)
        {
            // 1. 取得使用者資料
            var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.UserName == username);
            if (user == null)
                return (false, string.Empty);

            // 2. 從資料庫的鹽欄位轉回 byte[]
            byte[] salt = Convert.FromBase64String(user.PasswordSalt);

            // 3. 使用 Argon2 計算輸入密碼的雜湊值
            string hashInput = await ComputeArgon2HashAsync(password, salt);

            // 4. 比對雜湊結果是否一致
            if (hashInput != user.PasswordHash)
                return (false, string.Empty);

            // 5. 產生 JWT (這裡範例角色為 "User"，你可以根據你的 User 模型或其他邏輯修改)
            string token = _jwtService.GenerateToken(user.Id.ToString(), user.UserName, "User");

            return (true, token);
        }
        public async Task<(bool RegisteSuccess, User? user, string Jwt, string refreshJwt)> RegisterUserAsync(string username, string plainPassword)
        {
            if (username == "" || await _dbContext.Users.AnyAsync(u => u.UserName == username))
                return (false, null, "", "");
            // 定義正則：只允許英文大小寫、數字、@
            Regex validPattern = new Regex(@"^[A-Za-z0-9@]+$");

            // 驗證帳號
            if (!validPattern.IsMatch(username))
            {
                return (false, null, "", "");
            }

            // 驗證密碼
            if (!validPattern.IsMatch(plainPassword))
            {
                return (false, null, "", "");
            }
            // 產生隨機鹽
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            string hash = await ComputeArgon2HashAsync(plainPassword, salt);

            var user = new User
            {
                UserName = username,
                DisplayName = username,
                PasswordSalt = Convert.ToBase64String(salt),
                PasswordHash = hash,
                LikeCount = 0,
                DislikeCount = 0,
                ActiveMapCount = 0,
                SolvedMapCount = 0,
                AbandonedMapCount = 0,
                CreateTime = DateTime.Today,
                LastLoginTime = DateTime.Today
            };

            _dbContext.Users.Add(user);
            int affected = await _dbContext.SaveChangesAsync();
            bool registeSuccess = false;
            string token = string.Empty;
            string refreshJwt = string.Empty;
            if (affected > 0)
            {
                registeSuccess = true;
                token = _jwtService.GenerateToken(user.Id.ToString(), user.UserName, "User");
                refreshJwt = JwtService.GenerateSecureToken(32);
            }
            return (registeSuccess, user, token, refreshJwt);
        }
        public async Task<bool> DeleteAccountAsync(User user)
        {
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }


    }
}
