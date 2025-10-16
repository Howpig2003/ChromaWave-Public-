using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System;
namespace ChromaWave.Controllers;

[Route("cultrue")]
[AllowAnonymous]
public class CultureController : Controller
{
    [HttpPost("set-language")]
    public IActionResult SetLanguage(string culture, string returnUrl = "/")
    {
        if (!string.IsNullOrEmpty(culture))
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new Microsoft.AspNetCore.Http.CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true, // GDPR 或 Cookie Policy 必要時
                    HttpOnly = false
                }
            );
        }

        return LocalRedirect(returnUrl); // 導回原本頁面
    }
}