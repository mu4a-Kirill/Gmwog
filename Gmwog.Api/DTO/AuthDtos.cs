namespace Gmwog.Api.DTO
{
    public sealed class RegisterRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public sealed class LoginRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public sealed class UserDto
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
    }

    public sealed class AuthResponse
    {
        public string AccessToken { get; set; }
        public string TokenType { get; set; }
        public int ExpiresIn { get; set; }
        public UserDto User { get; set; }
    }
}
