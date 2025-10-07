using Microsoft.Extensions.Logging;
using Supabase;
using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;
using System;
using System.Threading.Tasks;

namespace WeatherApplication.Services
{
    public class SupabaseService
    {
        private readonly IGotrueClient<User, Session> _auth;
        private readonly ILogger<SupabaseService> _logger;

        public SupabaseService(Supabase.Client client, ILogger<SupabaseService> logger)
        {
            _auth = client.Auth;
            _logger = logger;
        }

        /// <summary>
        /// Gets the currently authenticated user, or null if not authenticated.
        /// </summary>
        public async Task<User?> GetUserAsync()
        {
            try
            {
                var session = await GetSessionAsync(); // Reuse GetSessionAsync for consistency
                if (session == null || string.IsNullOrEmpty(session.AccessToken))
                    return null;

                return await _auth.GetUser(session.AccessToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while trying to get the Supabase user.");
                return null;
            }
        }

        /// <summary>
        /// Gets the current session, or null if not authenticated.
        /// </summary>
        public async Task<Session?> GetSessionAsync()
        {
            try
            {
                return await _auth.RetrieveSessionAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the Supabase session.");
                return null;
            }
        }

        /// <summary>
        /// Returns true if the user is authenticated and the session is not expired.
        /// </summary>
        public async Task<bool> IsUserAuthenticated()
        {
            var session = await GetSessionAsync();
            return session != null && !session.Expired();
        }

        /// <summary>
        /// Gets the current access token, or null if not authenticated.
        /// </summary>
        public async Task<string?> GetAccessTokenAsync()
        {
            var session = await GetSessionAsync();
            return session?.AccessToken;
        }

        /// <summary>
        /// Gets the user ID of the currently authenticated user, or null.
        /// </summary>
        public async Task<string?> GetUserIdAsync()
        {
            var user = await GetUserAsync();
            return user?.Id;
        }

        /// <summary>
        /// Exposes the raw IGotrueClient for advanced operations.
        /// </summary>
        public IGotrueClient<User, Session> GetAuthClient()
        {
            return _auth;
        }
    }
}