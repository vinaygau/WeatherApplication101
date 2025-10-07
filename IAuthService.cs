using System.Collections.Generic;
using System.Threading.Tasks;
using Supabase.Gotrue;
using AppConstants = WeatherApplication.Utilities.Constants;

namespace WeatherApplication.Services
{
    public interface IAuthService
    {
        Task<Session?> LoginAsync(string email, string password);
        Task<Session?> SignUpAsync(string email, string password, Dictionary<string, object>? userMetadata = null);
        Task LogoutAsync();
        Task<User?> GetUserAsync();
        Task SignInToAspNetCore(Session session);
        Task<Session?> GetSessionAsync();
        Task<bool> SendMagicLinkAsync(string email);
        Task<bool> ResendConfirmationEmailAsync(string email); // Added for email verification flow
        Task<bool> VerifyEmailWithCodeAsync(string email, string code); // Added for confirmation code verification
        Task<Session?> VerifyOtpAsync(string email, string token, AppConstants.AppOtpType type);
        Task<Session?> VerifyEmail(string email, string token);
        Task<bool> SendPasswordResetEmailAsync(string email);
        Task<Session?> ResetPasswordAsync(string token, string newPassword);
        Task<User?> UpdatePasswordAsync(string newPassword);
        Task<User?> UpdateProfileAsync(string fullName, string? email = null);
        Task<bool> IsSessionValid();
        Task<bool> AuthenticateWithTokensAsync(string accessToken, string refreshToken);
    }
}
