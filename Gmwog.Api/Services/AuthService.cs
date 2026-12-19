using Gmwog.Api.Data;
using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Helpers;

namespace Gmwog.Api.Services
{
    public sealed class AuthService
    {
        private readonly GmwogDbEntities _db;

        public AuthService(GmwogDbEntities db)
        {
            _db = db;
        }

        public AuthResponse Register(RegisterRequest request)
        {
            if (request == null)
                throw new ApiException(HttpStatusCode.BadRequest, "Передайте данные регистрации.");

            var login = (request.Login ?? string.Empty).Trim();
            if (login.Length < 3 || login.Length > 50)
                throw new ApiException(HttpStatusCode.BadRequest, "Логин должен содержать от 3 до 50 символов.");
            if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
                throw new ApiException(HttpStatusCode.BadRequest, "Пароль должен содержать не менее 6 символов.");
            if (request.Password != request.ConfirmPassword)
                throw new ApiException(HttpStatusCode.BadRequest, "Пароли не совпадают.");
            if (_db.Users.Any(item => item.Login == login))
                throw new ApiException(HttpStatusCode.Conflict, "Пользователь с таким логином уже существует.");

            var role = _db.Roles.Single(item => item.Code == "User");
            var user = new User
            {
                Login = login,
                PasswordHash = Crypto.HashPassword(request.Password),
                RoleId = role.RoleId,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            return CreateResponse(user);
        }

        public AuthResponse Login(LoginRequest request)
        {
            if (request == null)
                throw new ApiException(HttpStatusCode.BadRequest, "Передайте логин и пароль.");

            var login = (request.Login ?? string.Empty).Trim();
            var user = _db.Users.Include(item => item.Role)
                .SingleOrDefault(item => item.Login == login);
            if (user == null || string.IsNullOrEmpty(request.Password) ||
                !Crypto.VerifyHashedPassword(user.PasswordHash, request.Password))
                throw new ApiException(HttpStatusCode.Unauthorized, "Неверный логин или пароль.");

            return CreateResponse(user);
        }

        public UserDto GetUser(int userId)
        {
            var user = _db.Users.Include(item => item.Role)
                .SingleOrDefault(item => item.UserId == userId);
            if (user == null)
                throw new ApiException(HttpStatusCode.NotFound, "Пользователь не найден.");
            return ToDto(user);
        }

        public void EnsureAdministrator()
        {
            var adminRole = _db.Roles.SingleOrDefault(role => role.Code == "Admin");
            if (adminRole == null)
                throw new InvalidOperationException("Роль Admin отсутствует в базе данных.");
            if (_db.Users.Any(user => user.RoleId == adminRole.RoleId))
                return;

            var login = System.Web.Configuration.WebConfigurationManager.AppSettings["AdminLogin"] ?? "admin";
            var password = System.Web.Configuration.WebConfigurationManager.AppSettings["AdminPassword"] ?? "Admin123!";
            _db.Users.Add(new User
            {
                Login = login,
                PasswordHash = Crypto.HashPassword(password),
                RoleId = adminRole.RoleId,
                CreatedAt = DateTime.UtcNow
            });
            _db.SaveChanges();
        }

        private static AuthResponse CreateResponse(User user)
        {
            return new AuthResponse
            {
                AccessToken = JwtTokenService.CreateToken(user),
                TokenType = "Bearer",
                ExpiresIn = 8 * 60 * 60,
                User = ToDto(user)
            };
        }

        private static UserDto ToDto(User user)
        {
            return new UserDto
            {
                UserId = user.UserId,
                Login = user.Login,
                Role = user.Role.Code
            };
        }
    }
}
