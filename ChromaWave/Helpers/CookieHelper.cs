namespace ChromaWave.Helpers
{
    public static class CookieHelper
    {
        public static void SetCookie(this HttpResponse response,
            string name,
            string value,
            TimeSpan? expires = null,
            string? path = "/",
            SameSiteMode sameSite = SameSiteMode.Strict,
            bool httpOnly = true,
            bool secure = true)
        {
            var options = new CookieOptions
            {
                HttpOnly = httpOnly,
                Secure = secure,
                SameSite = sameSite,
                Path = path,
                Expires = DateTimeOffset.UtcNow.Add(expires ?? TimeSpan.FromHours(2))
            };

            response.Cookies.Append(name, value, options);
        }
    }
}
