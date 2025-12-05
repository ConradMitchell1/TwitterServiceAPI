using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TwitterServiceAPI.Interfaces;
using static System.Net.WebRequestMethods;

namespace TwitterServiceAPI.Services
{
    public class SocialService : ISocialService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        public SocialService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;

        }
        public async Task<HttpResponseMessage> PostToX(string message)
        {
            var accessToken = _config["Twitter:UserAccessToken"];
            var payload = new
            {
                text = message,
            };

            var json = JsonSerializer.Serialize(payload);

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.x.com/2/tweets");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(httpRequest);

            return response;
        }

        public async Task<HttpResponseMessage> RefreshAsync()
        {
            var clientId = _config["Twitter:ClientId"];
            var clientSecret = _config["Twitter:ClientSecret"];
            var refreshToken = _config["Twitter:RefreshToken"];

            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken,
                ["client_id"] = clientId
            };
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.x.com/2/oauth2/token");
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
            req.Content = new FormUrlEncodedContent(form);

            var resp = await _http.SendAsync(req);

            return resp;
        }
    }
}
