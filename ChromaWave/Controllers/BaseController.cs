using ChromaWave.Data;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Mvc;
namespace ChromaWave.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly JwtService _jwtService;
        protected readonly AppDbContext _dbContext;
        protected readonly ValidService _validService;
        protected readonly JsonService _jsonService;

        public BaseController(JwtService jwtService, AppDbContext dbContext ,ValidService validService, JsonService jsonService)
        {
            _jwtService = jwtService;
            _dbContext = dbContext;
            _validService = validService;
            _jsonService = jsonService;
        }

        protected async Task<User?> GetUserFromJwt()
        {
            if (!Request.Cookies.TryGetValue("jwtToken", out var jwtToken))
                return null;
            //var authHeader = HttpContext?.Request?.Headers["Authorization"].FirstOrDefault();
            //if (string.IsNullOrEmpty(authHeader)) return null;

            //const string bearerPrefix = "Bearer ";
            //if (!authHeader.StartsWith(bearerPrefix)) return null;

            //var jwtToken = authHeader[bearerPrefix.Length..];
            return await _jwtService.GetUserByJwt(jwtToken);
        }
    }
}
