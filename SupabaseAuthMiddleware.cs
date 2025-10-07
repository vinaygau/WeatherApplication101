using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Supabase.Gotrue;
using System.Linq;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApplication.Middleware
{
    public class SupabaseAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SupabaseAuthMiddleware> _logger;
        private readonly string _supabaseJwtSecret;

        public SupabaseAuthMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<SupabaseAuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
            _supabaseJwtSecret = configuration["Supabase:JwtSecret"] ?? throw new InvalidOperationException("Supabase:JwtSecret is not configured.");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? accessToken = context.Request.Cookies["supabase-access-token"];

            if (!string.IsNullOrEmpty(accessToken))
            {
                try
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.ASCII.GetBytes(_supabaseJwtSecret);
                    tokenHandler.ValidateToken(accessToken, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ClockSkew = TimeSpan.Zero
                    }, out SecurityToken validatedToken);

                    var jwtToken = (JwtSecurityToken)validatedToken!; // Null-forgiving operator used here
                    var userId = jwtToken.Claims.FirstOrDefault(x => x.Type == "sub")?.Value;
                    var email = jwtToken.Claims.FirstOrDefault(x => x.Type == "email")?.Value;

                    if (userId != null)
                    {
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, userId),
                            new Claim(ClaimTypes.Name, email ?? userId)
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, "SupabaseAuth");
                        context.User = new ClaimsPrincipal(claimsIdentity);
                    }
                }
                catch (SecurityTokenExpiredException)
                {
                    _logger.LogWarning("Supabase JWT token expired.");
                    // Optionally, clear the expired cookie or redirect to login
                    context.Response.Cookies.Delete("supabase-access-token");
                    context.Response.Cookies.Delete("supabase-refresh-token");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Supabase JWT token validation failed.");
                }
            }

            await _next(context);
        }
    }

    public static class SupabaseAuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseSupabaseAuth(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SupabaseAuthMiddleware>();
        }
    }
}
