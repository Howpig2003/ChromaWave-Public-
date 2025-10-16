using ChromaWave.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;

namespace ChromaWave.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var jwtToken = Request.Cookies["jwtToken"];
            if (!string.IsNullOrEmpty(jwtToken))
            {
                var handler = new JwtSecurityTokenHandler();
                JwtSecurityToken token;
                try
                {
                    token = handler.ReadJwtToken(jwtToken);
                }
                catch
                {
                    return View();
                }

                // ¨ú±o exp¡]¬í¯Å UNIX timestamp¡^
                if (token.Payload.TryGetValue("exp", out object? expObj)
                    && expObj != null
                    && long.TryParse(expObj.ToString(), out long exp))
                {
                    var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    if (exp < now)
                    {
                        return RedirectToAction("Refresh", "Account", new { returnUrl = "/home/index" });
                    }
                }
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
