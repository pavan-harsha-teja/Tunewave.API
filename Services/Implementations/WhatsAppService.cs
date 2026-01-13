using System.Text;
using System.Text.Json;
using Tunewave.API.Services.Interfaces;

namespace Tunewave.API.Services.Implementations
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WhatsAppService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        // ================= ADMIN NOTIFICATION =================
        public async Task SendAdminNotificationAsync(string message)
        {
            var apiUrl = _configuration["WhatsApp:ApiUrl"];
            var appKey = _configuration["WhatsApp:AppKey"];
            var authKey = _configuration["WhatsApp:AuthKey"];
            var deviceNumber = _configuration["WhatsApp:AdminNumber"];

            ValidateConfig(apiUrl, appKey, authKey, deviceNumber);

            var payload = new
            {
                appkey = appKey,
                authkey = authKey,
                from = deviceNumber,
                to = deviceNumber,
                message = message
            };

            await SendAsync(apiUrl, payload);
        }

        // ================= USER OTP =================
        public async Task SendUserOtpAsync(string phoneNumber, string message)
        {
            var apiUrl = _configuration["WhatsApp:ApiUrl"];
            var appKey = _configuration["WhatsApp:AppKey"];
            var authKey = _configuration["WhatsApp:AuthKey"];
            var deviceNumber = _configuration["WhatsApp:AdminNumber"];

            ValidateConfig(apiUrl, appKey, authKey, deviceNumber);

            var payload = new
            {
                appkey = appKey,
                authkey = authKey,
                from = deviceNumber,
                to = phoneNumber,
                message = message
            };

            await SendAsync(apiUrl, payload);
        }


        // ================= COMMON SEND =================
        private async Task SendAsync(string apiUrl, object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            Console.WriteLine("WHATSAPP PAYLOAD: " + json);

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);
            var body = await response.Content.ReadAsStringAsync();

            Console.WriteLine("WHATSAPP STATUS: " + response.StatusCode);
            Console.WriteLine("WHATSAPP BODY: " + body);

            if (!response.IsSuccessStatusCode)
                throw new Exception("WhatsApp API failed: " + body);
        }

        private static void ValidateConfig(
            string apiUrl,
            string appKey,
            string authKey,
            string number)
        {
            if (string.IsNullOrWhiteSpace(apiUrl) ||
                string.IsNullOrWhiteSpace(appKey) ||
                string.IsNullOrWhiteSpace(authKey) ||
                string.IsNullOrWhiteSpace(number))
            {
                throw new Exception("WhatsApp configuration missing.");
            }
        }
        public async Task SendMessageAsync(string phoneNumber, string message)
        {
            var payload = new
            {
                to = phoneNumber,
                message = message
            };

            // Call WhatsApp API here
            await Task.CompletedTask;
        }

    }
}
