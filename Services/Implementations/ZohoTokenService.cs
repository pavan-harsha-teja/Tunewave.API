using System.Text.Json;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Tunewave.API.Services.Implementations
{
    public class ZohoTokenService
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpFactory;

        public ZohoTokenService(IConfiguration config, IHttpClientFactory httpFactory)
        {
            _config = config;
            _httpFactory = httpFactory;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            // ✅ MUST MATCH appsettings.json
            var clientId = _config["ZohoBooks:ClientId"];
            var clientSecret = _config["ZohoBooks:ClientSecret"];
            var refreshToken = _config["ZohoBooks:RefreshToken"];

            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrWhiteSpace(clientSecret) ||
                string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new Exception("Zoho configuration missing in appsettings.json");
            }

            var client = _httpFactory.CreateClient();

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "refresh_token", refreshToken }
            });

            // ✅ ABSOLUTE URL (IMPORTANT)
            var response = await client.PostAsync(
                "https://accounts.zoho.in/oauth/v2/token",
                content
            );

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zoho token error: {json}");

            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("access_token", out var tokenElement))
                throw new Exception("Zoho access_token not found in response");

            return tokenElement.GetString()!;
        }
    }
}
