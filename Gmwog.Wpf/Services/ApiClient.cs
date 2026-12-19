using Gmwog.Wpf.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Gmwog.Wpf.Services
{
    public sealed class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;

        public ApiClient()
        {
            var baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "https://localhost:44383/";
            BaseAddress = new Uri(baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/");
            _httpClient = new HttpClient { BaseAddress = BaseAddress };
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public Uri BaseAddress { get; private set; }
        public UserDto CurrentUser { get; private set; }
        public bool IsAuthenticated { get { return CurrentUser != null; } }
        public bool IsAdmin { get { return IsAuthenticated && CurrentUser.Role == "Admin"; } }

        public async Task<AuthResponse> LoginAsync(string login, string password)
        {
            var response = await PostAsync<AuthResponse>("api/auth/login", new LoginRequest
            {
                Login = login,
                Password = password
            });
            SetSession(response);
            return response;
        }

        public async Task<AuthResponse> RegisterAsync(string login, string password, string confirmPassword)
        {
            var response = await PostAsync<AuthResponse>("api/auth/register", new RegisterRequest
            {
                Login = login,
                Password = password,
                ConfirmPassword = confirmPassword
            });
            SetSession(response);
            return response;
        }

        public void Logout()
        {
            CurrentUser = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public Task<T> GetAsync<T>(string url)
        {
            return SendAsync<T>(HttpMethod.Get, url, null);
        }

        public Task<T> PostAsync<T>(string url, object body)
        {
            return SendAsync<T>(HttpMethod.Post, url, body);
        }

        public Task PostNoContentAsync(string url, object body)
        {
            return SendNoContentAsync(HttpMethod.Post, url, body);
        }

        public Task<T> PutAsync<T>(string url, object body)
        {
            return SendAsync<T>(HttpMethod.Put, url, body);
        }

        public Task PutNoContentAsync(string url, object body)
        {
            return SendNoContentAsync(HttpMethod.Put, url, body);
        }

        public Task DeleteAsync(string url)
        {
            return SendNoContentAsync(HttpMethod.Delete, url, null);
        }

        public Task<T> DeleteAsyncWithResult<T>(string url)
        {
            return SendAsync<T>(HttpMethod.Delete, url, null);
        }

        private void SetSession(AuthResponse response)
        {
            CurrentUser = response.User;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", response.AccessToken);
        }

        private async Task<T> SendAsync<T>(HttpMethod method, string url, object body)
        {
            var content = await SendAsync(method, url, body);
            if (string.IsNullOrWhiteSpace(content))
                return default(T);
            return JsonConvert.DeserializeObject<T>(content);
        }

        private async Task SendNoContentAsync(HttpMethod method, string url, object body)
        {
            await SendAsync(method, url, body);
        }

        private async Task<string> SendAsync(HttpMethod method, string url, object body)
        {
            using (var request = new HttpRequestMessage(method, url))
            {
                if (body != null)
                    request.Content = new StringContent(
                        JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                using (var response = await _httpClient.SendAsync(request))
                {
                    var content = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw CreateException(response.StatusCode, content);
                    return content;
                }
            }
        }

        private static ApiClientException CreateException(HttpStatusCode statusCode, string content)
        {
            var message = "Ошибка API: " + (int)statusCode;
            try
            {
                var json = JObject.Parse(content);
                message = json.Value<string>("message") ?? message;
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(content) && content.Length < 500)
                    message = content;
            }
            return new ApiClientException(statusCode, message);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }

    public sealed class ApiClientException : Exception
    {
        public ApiClientException(HttpStatusCode statusCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public HttpStatusCode StatusCode { get; private set; }
    }
}
