// SupabaseData.cs
using System;
using System.Collections.Generic;
using Supabase.Gotrue;

namespace WeatherApplication.Models
{
    /// <summary>
    /// Represents the user data structure stored in Supabase
    /// </summary>
    public class SupabaseUserData
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? LastSignInAt { get; set; }
        public Dictionary<string, object>? UserMetadata { get; set; }
        public Dictionary<string, object>? AppMetadata { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets the user's full name from metadata if available
        /// </summary>
        public string? FullName 
        {
            get
            {
                if (UserMetadata != null && UserMetadata.TryGetValue("full_name", out var fullName))
                {
                    return fullName.ToString();
                }
                return null;
            }
        }

        /// <summary>
        /// Converts from Supabase's User model to our local model
        /// </summary>
        public static SupabaseUserData FromSupabaseUser(User user)
        {
            return new SupabaseUserData
            {
                Id = user.Id ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Phone = user.Phone,
                ConfirmedAt = user.ConfirmedAt,
                LastSignInAt = user.LastSignInAt,
                UserMetadata = user.UserMetadata,
                AppMetadata = user.AppMetadata,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }

    /// <summary>
    /// Represents the session data structure from Supabase
    /// </summary>
    public class SupabaseSessionData
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = string.Empty;
        public User? User { get; set; }
        public DateTime ExpiresAt { get; set; }
        public long ExpiresInSeconds { get; set; }

        /// <summary>
        /// Checks if the session has expired
        /// </summary>
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        /// <summary>
        /// Converts from Supabase's Session model to our local model
        /// </summary>
        public static SupabaseSessionData FromSupabaseSession(Session session)
        {
            return new SupabaseSessionData
            {
                AccessToken = session.AccessToken ?? string.Empty,
                RefreshToken = session.RefreshToken ?? string.Empty,
                TokenType = session.TokenType ?? string.Empty,
                User = session.User,
                ExpiresAt = session.ExpiresAt(),
                ExpiresInSeconds = session.ExpiresIn
            };
        }

        /// <summary>
        /// Gets the expiration time as a DateTime by adding seconds to current time
        /// </summary>
        public DateTime GetExpirationFromNow()
        {
            return DateTime.UtcNow.AddSeconds(ExpiresInSeconds);
        }
    }

    /// <summary>
    /// Represents the OTP verification request data
    /// </summary>
    public class OtpVerificationRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Type { get; set; } = "email";
    }

    /// <summary>
    /// Represents the password reset request data
    /// </summary>
    public class PasswordResetRequest
    {
        public string Email { get; set; } = string.Empty;
        public string RedirectTo { get; set; } = "/auth/reset-password";
    }

    /// <summary>
    /// Represents the user update attributes
    /// </summary>
    public class UserUpdateAttributes
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public Dictionary<string, object>? Data { get; set; }
    }
}