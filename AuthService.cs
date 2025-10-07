using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WeatherApplication.Models; // Contains custom exceptions like EmailNotConfirmedException
using WeatherApplication.Services;
using WeatherApplication.Utilities; // Added to resolve OtpType

namespace WeatherApplication.Services
{
    public class AuthService : IAuthService
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly ILogger<AuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(Supabase.Client supabaseClient, ILogger<AuthService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _supabaseClient = supabaseClient;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Session?> LoginAsync(string email, string password)
        {
            try
            {
                var session = await _supabaseClient.Auth.SignIn(email, password);
                return session;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Login failed: {Message}", ex.Message);
                if (ex.Message.Contains("Email not confirmed"))
                {
                    throw new EmailNotConfirmedException("Email not confirmed.", "email_not_confirmed", ex);
                }
                throw;
            }
        }

        public async Task<bool> ResendConfirmationEmailAsync(string email)
        {
            try
            {
                await _supabaseClient.Auth.SignUp(email, "tempPassword");
                return true;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Error resending confirmation email: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<Session?> SignUpAsync(string email, string password, Dictionary<string, object>? userMetadata = null)
        {
            try
            {
                var options = new SignUpOptions { Data = userMetadata };
                var session = await _supabaseClient.Auth.SignUp(email, password, options);
                return session;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Registration failed: {Message}", ex.Message);
                throw;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                await _supabaseClient.Auth.SignOut();
                if (_httpContextAccessor.HttpContext != null)
                {
                    await _httpContextAccessor.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed.");
            }
        }

        public Task<User?> GetUserAsync()
        {
            if (_supabaseClient?.Auth?.CurrentUser == null)
            {
                return Task.FromResult<User?>(null);
            }
            return Task.FromResult<User?>(_supabaseClient.Auth.CurrentUser);
        }

        public async Task SignInToAspNetCore(Session session)
        {
            if (session?.User == null)
            {
                _logger.LogWarning("Cannot sign in, session or user is null.");
                return;
            }
            if (_httpContextAccessor.HttpContext == null)
            {
                _logger.LogError("HttpContext is null during SignInToAspNetCore.");
                return;
            }

            // Use the CookieManager static helper to create a ClaimsPrincipal and AuthenticationProperties.
            var principal = CookieManager.CreatePrincipal(session, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = CookieManager.CreateProperties(session);

            await _httpContextAccessor.HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);
        }

        public async Task<Session?> GetSessionAsync()
        {
            try
            {
                var session = await _supabaseClient.Auth.RetrieveSessionAsync();
                return session;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Error retrieving session.");
                return null;
            }
        }

        public async Task<bool> SendMagicLinkAsync(string email)
        {
            try
            {
                // Optionally include a redirect URL if desired.
                var options = new SignInOptions
                {
                    RedirectTo = $"{_httpContextAccessor.HttpContext?.Request.Scheme}://{_httpContextAccessor.HttpContext?.Request.Host}/auth/callback"
                };
                await _supabaseClient.Auth.SignIn(email, options);
                return true;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Error sending magic link.");
                return false;
            }
        }

        public async Task<Session?> VerifyOtpAsync(string email, string token, WeatherApplication.Utilities.Constants.AppOtpType type)
        {
            try
            {
                Session? session = null;
                if (type == WeatherApplication.Utilities.Constants.AppOtpType.EmailVerification)
                {
                    session = await _supabaseClient.Auth.VerifyOTP(email, token, Supabase.Gotrue.Constants.EmailOtpType.Signup);
                }
                else if (type == WeatherApplication.Utilities.Constants.AppOtpType.PasswordReset)
                {
                    session = await _supabaseClient.Auth.VerifyOTP(email, token, Supabase.Gotrue.Constants.EmailOtpType.Recovery);
                }
                else
                {
                    // For other OTP types, assume MobileOtpType or throw an error if not supported
                    var supabaseMobileOtpType = (Supabase.Gotrue.Constants.MobileOtpType)(int)type;
                    session = await _supabaseClient.Auth.VerifyOTP(email, token, supabaseMobileOtpType);
                }
                
                return session;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "OTP verification failed: {Message}", ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during OTP verification.");
                return null;
            }
        }

        public async Task<Session?> VerifyEmail(string email, string token)
        {
            try
            {
                var session = await VerifyOtpAsync(email, token, WeatherApplication.Utilities.Constants.AppOtpType.EmailVerification);
                return session;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Email verification failed: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during email verification.");
                throw;
            }
        }

        public async Task<bool> SendPasswordResetEmailAsync(string email)
        {
            try
            {
                await _supabaseClient.Auth.ResetPasswordForEmail(email);
                return true;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Error sending password reset email: {Message}", ex.Message);
                return false;
            }
        }

        public async Task<Session?> ResetPasswordAsync(string token, string newPassword)
        {
            try
            {
                var session = await _supabaseClient.Auth.VerifyOTP(token, newPassword, Supabase.Gotrue.Constants.EmailOtpType.Recovery);
                return session;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Error resetting password: {Message}", ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during password reset.");
                return null;
            }
        }

        public async Task<User?> UpdatePasswordAsync(string newPassword)
        {
            try
            {
                var user = await _supabaseClient.Auth.Update(new UserAttributes { Password = newPassword });
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating password.");
                return null;
            }
        }

        public async Task<User?> UpdateProfileAsync(string fullName, string? email = null)
        {
            try
            {
                var updates = new UserAttributes
                {
                    Data = new Dictionary<string, object> { { "full_name", fullName } }
                };

                if (!string.IsNullOrEmpty(email))
                {
                    updates.Email = email;
                }

                var user = await _supabaseClient.Auth.Update(updates);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile.");
                return null;
            }
        }

        public async Task<bool> IsSessionValid()
        {
            var session = await GetSessionAsync();
            return session != null && session.ExpiresAt() > DateTime.UtcNow;
        }

        public async Task<bool> AuthenticateWithTokensAsync(string accessToken, string refreshToken)
        {
            try
            {
                var session = await _supabaseClient.Auth.SetSession(accessToken, refreshToken);
                return session != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error authenticating with tokens.");
                return false;
            }
        }

        public async Task<bool> VerifyEmailWithCodeAsync(string email, string code)
        {
            try
            {
                var session = await _supabaseClient.Auth.VerifyOTP(email, code, Supabase.Gotrue.Constants.EmailOtpType.Signup);
                return session != null;
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Email verification with code failed: {Message}", ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during email verification with code.");
                return false;
            }
        }
    }
}
