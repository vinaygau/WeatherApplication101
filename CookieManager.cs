using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Supabase.Gotrue;
using System;

namespace WeatherApplication.Services
{
    public static class CookieManager
    {
        public static ClaimsPrincipal CreatePrincipal(Session session, string authenticationScheme)
        {
            // Minimal implementation; adjust claims as needed.
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, session.User!.Id ?? string.Empty),
                new Claim(ClaimTypes.Email, session.User!.Email ?? string.Empty)
            };
            var identity = new ClaimsIdentity(claims, authenticationScheme);
            return new ClaimsPrincipal(identity);
        }

        public static AuthenticationProperties CreateProperties(Session session)
        {
            // Minimal implementation; add options as needed.
            return new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = session.ExpiresAt()
            };
        }
    }
}
