namespace WeatherApplication.Models
{
    public class SupabaseAuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public SupabaseUser? User { get; set; }
    }

    public class SupabaseUser
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Dictionary<string, object>? UserMetadata { get; set; }
    }

    public class SupabaseAuthRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}