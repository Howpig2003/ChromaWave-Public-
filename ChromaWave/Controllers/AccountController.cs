using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ChromaWave.Controllers
{
    [Route("account")]
    [ApiController]
    [Authorize]
    public class AccountController : BaseController
    {
        protected readonly AccountService _accountService;
        public AccountController(AccountService accountService, JwtService jwtService, AppDbContext dbContext, ValidService validService, JsonService jsonService) 
            : base(jwtService, dbContext, validService, jsonService)
        {
            _accountService = accountService;
        }

        // 註冊
        // 功能描述：創建使用者帳號，驗證輸入資料，儲存用戶名稱、密碼哈希和鹽值至Users表
        [HttpGet("register")]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterPost()
        {
            // TODO: 驗證輸入資料（名稱唯一性、密碼強度等）
            // TODO: 生成密碼哈希和鹽值
            // TODO: 儲存新用戶到Users表
            JsonDocument solutionInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement solutionInfoJsonElement = solutionInfoJsonDocument.RootElement;
            string? userName = solutionInfoJsonElement.GetProperty("userName").GetString();
            string? userPassword = solutionInfoJsonElement.GetProperty("userPassword").GetString();
            var (RegisteSuccess, user, Jwt, refreshJwt) = await _accountService.RegisterUserAsync(userName!, userPassword!);

            if (user ==null || !RegisteSuccess)
            {
                return ApiResultHelper.Error("註冊失敗，可能是用戶名已存在", 1000, 409);
            }
            Response.SetCookie("jwtToken", Jwt, TimeSpan.FromHours(1));
            user.RefreshToken = refreshJwt;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(30);
            await _dbContext.SaveChangesAsync(); // 儲存新的 refresh token 和過期時間
            Response.SetCookie("refreshToken", refreshJwt, TimeSpan.FromDays(30), "/account/refresh");
            return ApiResultHelper.Ok(new {success = true});
        }
        [HttpGet("login")]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        // 登入
        // 功能描述：驗證用戶名稱和密碼，成功則更新LastLoginTime並返回認證結果
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginPost()
        {
            // TODO: 驗證用戶名稱是否存在
            // TODO: 比對密碼哈希
            // TODO: 更新LastLoginTime
            JsonDocument solutionInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement solutionInfoJsonElement = solutionInfoJsonDocument.RootElement;
            string? userName = solutionInfoJsonElement.GetProperty("userName").GetString();
            string? userPassword = solutionInfoJsonElement.GetProperty("userPassword").GetString();
            var (LoginSuccess, Jwt) = await _accountService.LoginAsync(userName!, userPassword!);
            if (!LoginSuccess)
            {
                return ApiResultHelper.Error("登入失敗", 1000, 409);
            }
            Response.SetCookie("jwtToken", Jwt, TimeSpan.FromHours(1));
            
            User? user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if(user == null)
            {
                return ApiResultHelper.Error("登入失敗", 1000, 409);
            }
            else
            {
                user.LastLoginTime = DateTime.Today;
            }
            string newRefreshToken = JwtService.GenerateSecureToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(30);
            user.LastLoginTime = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(); // 儲存新的 refresh token 和過期時間
            Response.SetCookie("refreshToken", newRefreshToken, TimeSpan.FromDays(30), "/account/refresh");
            return ApiResultHelper.Ok(new { success = true });
        }
        [HttpGet("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(string returnUrl = "/")
        {
            // 1. 從 cookie 取得舊 refresh token
            var oldRefreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(oldRefreshToken))
                return RedirectToAction("Login", "Account", new { returnUrl });

            // 2. 驗證 refresh token
            User? user = await _dbContext.Users.FirstOrDefaultAsync(u => u.RefreshToken == oldRefreshToken);
            if (user == null)
                return RedirectToAction("Login", "Account", new { returnUrl });
            if (user.RefreshTokenExpiresAt <= DateTime.UtcNow)
            {
                return RedirectToAction("Login", "Account", new { returnUrl });
            }
            // 3. 刪除舊 refresh token，避免重放
            user.RefreshToken = null;
            user.RefreshTokenExpiresAt = null;
       

            // 4. 生成新的 access token
            var accessToken = _jwtService.GenerateToken(user.Id.ToString(), user.UserName, "User", 60);

            // 5. 生成新的 refresh token
            string newRefreshToken = JwtService.GenerateSecureToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(30);
            await _dbContext.SaveChangesAsync(); // 儲存新的 refresh token 和過期時間
            //存refresh json
            // 6. 設置新的 refresh token cookie
            Response.SetCookie("jwtToken", accessToken, TimeSpan.FromHours(1));
            Response.SetCookie("refreshToken", newRefreshToken, TimeSpan.FromDays(30), "/account/refresh");

            return Redirect(returnUrl);
        }
        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            User? user = await GetUserFromJwt();
            if(user == null)
            {
                return ApiResultHelper.Error("無效的使用者", 1001, 401);
            }
            if (Request.Cookies.ContainsKey("jwtToken"))
            {
                Response.Cookies.Delete("jwtToken");
            }
            //刪除 refresh token
            user.RefreshToken = null;
            user.RefreshTokenExpiresAt = null;
            await _dbContext.SaveChangesAsync();
            // 也可以做其他登出邏輯，例如更新資料庫的 LastLoginTime 或登出紀錄
            // TODO: 更新 LastLoginTime 或其他登出紀錄

            return RedirectToAction("Index", "Home");
        }

        // 資訊獲得
        // 功能描述：根據用戶ID或名稱，取得公開資訊（如關卡通過次數、創建次數、名稱等）
        [HttpGet("info")]
        public async Task<IActionResult> UserInfo(string userName = "")
        {
            User? user = null;
            if (userName == "")
            {
                user = await GetUserFromJwt();
            }
            else
            {
                user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            }
            if (user == null)
            {
                return ApiResultHelper.Error("無效的使用者", 1001, 404);
            }

            var publicUserInfo = new
            {
                displayName = user.DisplayName,     // 顯示名稱
                likeCount = user.LikeCount,
                dislikeCount = user.DislikeCount,
                solvedMapCount = user.SolvedMapCount,
                abandonedMapCount = user.AbandonedMapCount,
                bestSolvedMapsCount = user.BestSolvedMapsCount,
                createTime = user.CreateTime,
                lastLoginTime = user.LastLoginTime,
                isSelf = (userName == "")
            };
            return View(publicUserInfo);
        }

        // 修改資訊
        // 功能描述：變更使用者帳號資訊（如名稱），驗證新名稱的唯一性
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUserInfo()
        {
            // TODO: 驗證用戶ID是否存在
            // TODO: 檢查新名稱的唯一性
            // TODO: 更新Users表的Name欄位
            JsonDocument JsonDoc = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement jsonElement = JsonDoc.RootElement;
            string newName = jsonElement.GetProperty("newName").GetString() ?? string.Empty;
            User? user = await GetUserFromJwt();
            if (user == null)
            {
                return ApiResultHelper.Error("無效的使用者", 1001, 404);
            }
            Regex validPattern = new Regex(@"^[A-Za-z0-9@]+$");

            // 驗證帳號
            if (!validPattern.IsMatch(newName))
            {
                return ApiResultHelper.Error("帳號格式不合法，只允許英文大小寫、數字和@符號", 1000, 422);
            }
            user.DisplayName = newName;
            await _dbContext.SaveChangesAsync();
            return ApiResultHelper.Ok();
        }

        // 刪除帳號
        // 功能描述：清除指定用戶的所有資料，包括Users表記錄及相關UserMapActive、UserMapLike等
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAccount([FromQuery] int userId)
        {
            // TODO: 驗證用戶ID是否存在
            // TODO: 刪除Users表記錄及相關聯的UserMapActive、UserMapLike、UserMapDislike、UserMapSolved記錄
            // TODO: 更新Maps表的AuthorId相關記錄（可設為null或預設值）

            User? user = await GetUserFromJwt();
            if(user == null)
            {
                return ApiResultHelper.Error("無效的使用者", 1001, 401);
            }
            bool deleteSuccess = await _accountService.DeleteAccountAsync(user);
            if (!deleteSuccess)
            {
                return ApiResultHelper.Error("刪除帳號失敗", 1002, 500);
            }
            return ApiResultHelper.Ok();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Route("error")]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}