using Gmwog.Api.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Web.Configuration;

namespace Gmwog.Api.Infrastructure
{
    public static class JwtTokenService
    {
        private static readonly byte[] Secret = Encoding.UTF8.GetBytes(
            WebConfigurationManager.AppSettings["JwtSecret"]
            ?? "GMWOG_DEVELOPMENT_ONLY_SECRET_32_BYTES_MINIMUM_2026");

        private static string Issuer
        {
            get { return WebConfigurationManager.AppSettings["JwtIssuer"] ?? "GmwogApi"; }
        }

        private static string Audience
        {
            get { return WebConfigurationManager.AppSettings["JwtAudience"] ?? "GmwogWpf"; }
        }

        public static string CreateToken(User user)
        {
            var now = DateTimeOffset.UtcNow;
            var payload = new JwtPayload
            {
                Subject = user.UserId.ToString(),
                Name = user.Login,
                Role = user.Role.Code,
                Issuer = Issuer,
                Audience = Audience,
                IssuedAt = now.ToUnixTimeSeconds(),
                ExpiresAt = now.AddHours(8).ToUnixTimeSeconds()
            };

            var header = Base64UrlEncode(Encoding.UTF8.GetBytes(
                JsonConvert.SerializeObject(new { alg = "HS256", typ = "JWT" })));
            var body = Base64UrlEncode(Encoding.UTF8.GetBytes(
                JsonConvert.SerializeObject(payload)));
            var content = header + "." + body;
            var signature = Base64UrlEncode(Sign(content));
            return content + "." + signature;
        }

        public static ClaimsPrincipal ValidateToken(string token)
        {
            try
            {
                var parts = token.Split('.');
                if (parts.Length != 3)
                    return null;

                var header = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                    Encoding.UTF8.GetString(Base64UrlDecode(parts[0])));
                if (header == null || !header.ContainsKey("alg") ||
                    !string.Equals(Convert.ToString(header["alg"]), "HS256", StringComparison.Ordinal))
                    return null;

                var content = parts[0] + "." + parts[1];
                if (!AreEqual(Sign(content), Base64UrlDecode(parts[2])))
                    return null;

                var payload = JsonConvert.DeserializeObject<JwtPayload>(
                    Encoding.UTF8.GetString(Base64UrlDecode(parts[1])));
                var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (payload == null || payload.ExpiresAt <= now ||
                    payload.Issuer != Issuer || payload.Audience != Audience)
                    return null;

                var identity = new ClaimsIdentity(
                    "Bearer",
                    ClaimTypes.Name,
                    ClaimTypes.Role);
                identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, payload.Subject));
                identity.AddClaim(new Claim(ClaimTypes.Name, payload.Name));
                identity.AddClaim(new Claim(ClaimTypes.Role, payload.Role));
                identity.AddClaim(new Claim("sub", payload.Subject));
                identity.AddClaim(new Claim("role", payload.Role));
                return new ClaimsPrincipal(identity);
            }
            catch
            {
                return null;
            }
        }

        private static byte[] Sign(string content)
        {
            using (var hmac = new HMACSHA256(Secret))
                return hmac.ComputeHash(Encoding.UTF8.GetBytes(content));
        }

        private static bool AreEqual(byte[] first, byte[] second)
        {
            if (first == null || second == null || first.Length != second.Length)
                return false;

            var difference = 0;
            for (var i = 0; i < first.Length; i++)
                difference |= first[i] ^ second[i];
            return difference == 0;
        }

        private static string Base64UrlEncode(byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string value)
        {
            var base64 = value.Replace('-', '+').Replace('_', '/');
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
                case 0: break;
                default: throw new FormatException("Некорректный JWT.");
            }
            return Convert.FromBase64String(base64);
        }

        private sealed class JwtPayload
        {
            [JsonProperty("sub")]
            public string Subject { get; set; }
            [JsonProperty("name")]
            public string Name { get; set; }
            [JsonProperty("role")]
            public string Role { get; set; }
            [JsonProperty("iss")]
            public string Issuer { get; set; }
            [JsonProperty("aud")]
            public string Audience { get; set; }
            [JsonProperty("iat")]
            public long IssuedAt { get; set; }
            [JsonProperty("exp")]
            public long ExpiresAt { get; set; }
        }
    }
}
