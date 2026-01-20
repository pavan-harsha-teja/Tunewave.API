/*using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Models;

namespace Tunewave.API.Services.Implementations
{
    public class ZohoCrmService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ZohoTokenService _tokenService;

        public ZohoCrmService(
            HttpClient httpClient,
            IConfiguration config,
            ZohoTokenService tokenService)
        {
            _httpClient = httpClient;
            _config = config;
            _tokenService = tokenService;

            var baseUrl = _config["ZohoBooks:ApiBaseUrl"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new Exception("ZohoBooks ApiBaseUrl missing in appsettings.json");

            if (!baseUrl.EndsWith("/"))
                baseUrl += "/";

            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        // ===================================================
        // GET OR CREATE CUSTOMER IN ZOHO BOOKS
        // ===================================================
        public async Task<string> GetZohoCustomerIdAsync(InviteRequest invite)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            if (string.IsNullOrWhiteSpace(organizationId))
                throw new Exception("ZohoBooks OrganizationId missing");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            var encodedEmail = Uri.EscapeDataString(invite.Email);

            var searchUrl =
                $"contacts?organization_id={organizationId}&email={encodedEmail}";

            var searchResponse = await _httpClient.GetAsync(searchUrl);
            var searchJson = await searchResponse.Content.ReadAsStringAsync();

            if (searchResponse.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(searchJson);

                if (doc.RootElement.TryGetProperty("contacts", out var contacts) &&
                    contacts.GetArrayLength() > 0)
                {
                    return contacts[0]
                        .GetProperty("contact_id")
                        .GetString()!;
                }
            }
            var createBody = new
            {
                contact_name = $"{invite.FirstName} {invite.LastName}".Trim(),
                company_name = "SkillDoze",
                contact_type = "customer",

                contact_persons = new[]
                {
        new
        {
            first_name = invite.FirstName,
            last_name = invite.LastName,
            email = invite.Email,
            phone = invite.PhoneNumber,
            mobile = invite.PhoneNumber,
            is_primary_contact = true
        }
    }
            };


            var content = new StringContent(
                JsonSerializer.Serialize(createBody),
                Encoding.UTF8,
                "application/json"
            );

            var createUrl = $"contacts?organization_id={organizationId}";

            var createResponse = await _httpClient.PostAsync(createUrl, content);
            var createJson = await createResponse.Content.ReadAsStringAsync();

            if (!createResponse.IsSuccessStatusCode)
                throw new Exception($"Zoho create customer failed: {createJson}");

            using var createDoc = JsonDocument.Parse(createJson);

            return createDoc.RootElement
                .GetProperty("contact")
                .GetProperty("contact_id")
                .GetString()!;
        }

        // ===================================================
        // GET OR CREATE ITEM IN ZOHO BOOKS
        // ===================================================
        public async Task<string> GetOrCreateItemIdAsync(string productName)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            if (string.IsNullOrWhiteSpace(organizationId))
                throw new Exception("ZohoBooks OrganizationId missing");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            // Get list of items
            var itemsResponse = await _httpClient.GetAsync($"items?organization_id={organizationId}");
            var itemsJson = await itemsResponse.Content.ReadAsStringAsync();

            if (!itemsResponse.IsSuccessStatusCode)
                throw new Exception($"Zoho get items failed: {itemsJson}");

            using var itemsDoc = JsonDocument.Parse(itemsJson);
            if (itemsDoc.RootElement.TryGetProperty("items", out var items))
            {
                foreach (var item in items.EnumerateArray())
                {
                    if (item.TryGetProperty("name", out var nameProp))
                    {
                        if (string.Equals(nameProp.GetString(), productName, StringComparison.OrdinalIgnoreCase))
                        {
                            return item.GetProperty("item_id").GetString()!;
                        }
                    }
                }
            }

            // Create item if not found
            var createBody = new
            {
                name = productName,
                description = productName,
                rate = 0m,
                organization_id = organizationId
            };

            var content = new StringContent(
                JsonSerializer.Serialize(createBody),
                Encoding.UTF8,
                "application/json"
            );

            var createResponse = await _httpClient.PostAsync("items", content);
            var createJson = await createResponse.Content.ReadAsStringAsync();

            if (!createResponse.IsSuccessStatusCode)
                throw new Exception($"Zoho create item failed: {createJson}");

            using var createDoc = JsonDocument.Parse(createJson);

            return createDoc.RootElement
                .GetProperty("item")
                .GetProperty("item_id")
                .GetString()!;
        }

        // ===================================================
        // CREATE INVOICE IN ZOHO BOOKS
        // ===================================================
        public async Task<string> CreateInvoiceAsync(ZohoInvoiceDto dto, InviteRequest invite)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            if (string.IsNullOrWhiteSpace(organizationId))
                throw new Exception("ZohoBooks OrganizationId missing");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            var lineItems = new List<object>();

            foreach (var item in dto.Items)
            {
                lineItems.Add(new
                {
                    description = item.description, // <-- changed from item_name
                    quantity = item.Quantity,
                    rate = item.Rate
                });
            }


            var invoicePayload = new
            {
                customer_id = dto.CustomerId, // Use customer id from your DTO
                date = DateTime.UtcNow.ToString("yyyy-MM-dd"), // Invoice date (today)
                line_items = lineItems,
                notes = dto.Notes ?? string.Empty
            };

            var content = new StringContent(
                JsonSerializer.Serialize(invoicePayload),
                Encoding.UTF8,
                "application/json"
            );

            var url = $"invoices?organization_id={organizationId}&send=true";

            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zoho create invoice failed: {responseJson}");

            using var doc = JsonDocument.Parse(responseJson);

            return doc.RootElement.GetProperty("invoice").GetProperty("invoice_id").GetString()!;
        }
        public async Task SendInvoiceAsync(string invoiceId)
        {
            var accessToken = await _zohoTokenService.GetAccessTokenAsync();

            var url = $"https://books.zoho.in/api/v3/invoices/{invoiceId}/email";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            request.Content = new StringContent(
                JsonConvert.SerializeObject(new
                {
                    send_from_org_email_id = true
                }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Zoho invoice email failed: {error}");
            }
        }


    }
}*/
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Tunewave.API.DTOs.Integrations;
using Tunewave.API.Models;

namespace Tunewave.API.Services.Implementations
{
    public class ZohoCrmService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ZohoTokenService _tokenService;

        public ZohoCrmService(
            HttpClient httpClient,
            IConfiguration config,
            ZohoTokenService tokenService)
        {
            _httpClient = httpClient;
            _config = config;
            _tokenService = tokenService;

            var baseUrl = _config["ZohoBooks:ApiBaseUrl"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new Exception("ZohoBooks ApiBaseUrl missing in appsettings.json");

            if (!baseUrl.EndsWith("/"))
                baseUrl += "/";

            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        // ===================================================
        // GET OR CREATE CUSTOMER
        // ===================================================
        public async Task<string> GetZohoCustomerIdAsync(InviteRequest invite)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            if (string.IsNullOrWhiteSpace(organizationId))
                throw new Exception("ZohoBooks OrganizationId missing");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            var encodedEmail = Uri.EscapeDataString(invite.Email);
            var searchUrl = $"contacts?organization_id={organizationId}&email={encodedEmail}";

            var searchResponse = await _httpClient.GetAsync(searchUrl);
            var searchJson = await searchResponse.Content.ReadAsStringAsync();

            if (searchResponse.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(searchJson);
                if (doc.RootElement.TryGetProperty("contacts", out var contacts) &&
                    contacts.GetArrayLength() > 0)
                {
                    return contacts[0].GetProperty("contact_id").GetString()!;
                }
            }

            var createBody = new
            {
                contact_name = $"{invite.FirstName} {invite.LastName}".Trim(),
                company_name = "SkillDoze",
                contact_type = "customer",
                contact_persons = new[]
                {
                    new
                    {
                        first_name = invite.FirstName,
                        last_name = invite.LastName,
                        email = invite.Email,
                        phone = invite.PhoneNumber,
                        mobile = invite.PhoneNumber,
                        is_primary_contact = true
                    }
                }
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(createBody),
                Encoding.UTF8,
                "application/json"
            );

            var createUrl = $"contacts?organization_id={organizationId}";
            var createResponse = await _httpClient.PostAsync(createUrl, content);
            var createJson = await createResponse.Content.ReadAsStringAsync();

            if (!createResponse.IsSuccessStatusCode)
                throw new Exception($"Zoho create customer failed: {createJson}");

            using var createDoc = JsonDocument.Parse(createJson);
            return createDoc.RootElement.GetProperty("contact").GetProperty("contact_id").GetString()!;
        }

        // ===================================================
        // CREATE INVOICE
        // ===================================================
        
        public async Task<string> CreateInvoiceAsync(ZohoInvoiceDto dto, InviteRequest invite)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            if (string.IsNullOrWhiteSpace(organizationId))
                throw new Exception("ZohoBooks OrganizationId missing");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            var lineItems = dto.Items.Select(item => new
            {
                description = item.description,
                quantity = item.Quantity,
                rate = item.Rate
            }).ToList();

            var invoicePayload = new
            {
                customer_id = dto.CustomerId,
                date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                line_items = lineItems,
                notes = dto.Notes ?? string.Empty
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(invoicePayload),
                Encoding.UTF8,
                "application/json"
            );

            var url = $"invoices?organization_id={organizationId}";//&send=true";
            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zoho create invoice failed: {responseJson}");

            using var doc = JsonDocument.Parse(responseJson);
            return doc.RootElement.GetProperty("invoice").GetProperty("invoice_id").GetString()!;
        }
        /*
        public async Task<string> CreateInvoiceAsync(ZohoInvoiceDto dto, InviteRequest invite, bool sendEmail = false)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            var lineItems = dto.Items.Select(item => new
            {
                description = item.description,
                quantity = item.Quantity,
                rate = item.Rate
            }).ToList();

            var invoicePayload = new
            {
                customer_id = dto.CustomerId,
                date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                line_items = lineItems,
                notes = dto.Notes ?? string.Empty
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(invoicePayload),
                Encoding.UTF8,
                "application/json"
            );

            // ✅ Send invoice email automatically if flag is true
            var url = $"invoices?organization_id={organizationId}";
            if (sendEmail)
                url += "&send=true";

            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zoho create invoice failed: {responseJson}");

            using var doc = JsonDocument.Parse(responseJson);
            return doc.RootElement.GetProperty("invoice").GetProperty("invoice_id").GetString()!;
        }*/
        
        public async Task SendInvoiceAsync(string invoiceId,string customerEmail)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            var url = $"invoices/{invoiceId}/email?organization_id={organizationId}";

            int maxRetries = 3;
            int delayMs = 2000;
            Exception? lastException = null;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    using var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

                    // ✅ Important: JSON body required to send email
                    request.Content = new StringContent(
                        JsonConvert.SerializeObject(new
                        {
                            send_from_org_email_id = true,
                            to_mail_ids = new[] { customerEmail }

                           /* cc_mail_ids = new[]
                    {
                        _config["ZohoBooks:OrgEmail"]
                    }*/

                        }),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await _httpClient.SendAsync(request);
                    var responseJson = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // Email sent successfully
                        return;
                    }

                    lastException = new Exception(
                        $"Attempt {attempt}: {response.StatusCode} - {responseJson}"
                    );
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }

                // Wait before retrying
                if (attempt < maxRetries)
                    await Task.Delay(delayMs);
            }

            throw new Exception("Zoho invoice email failed after retries", lastException);
        }

        public async Task MarkInvoiceAsSentAsync(string invoiceId)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            var url = $"invoices/{invoiceId}/status/sent?organization_id={organizationId}";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Failed to mark invoice as sent: {content}");
        }
        /*
        public async Task SendInvoiceAsync(string invoiceId)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            var url = $"invoices/{invoiceId}/email?organization_id={organizationId}";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            // This body is required for Zoho to actually send the email
            request.Content = new StringContent(
                JsonConvert.SerializeObject(new
                {
                    send_from_org_email_id = true
                }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zoho invoice email failed: {responseJson}");

            // Optional: log for debugging
            //_logger.LogInformation("Invoice email sent: {Response}", responseJson);
        }
        */
        /*

        public async Task SendInvoiceAsync(string invoiceId)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();
            var organizationId = _config["ZohoBooks:OrganizationId"];

            var url = $"invoices/{invoiceId}/email?organization_id={organizationId}";

            int maxRetries = 3;
            int delayMs = 2000;
            Exception? lastException = null;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    using var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

                    var response = await _httpClient.SendAsync(request);
                    var responseJson = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // ✅ Email sent successfully
                        return;
                    }

                    lastException = new Exception(
                        $"Attempt {attempt}: {response.StatusCode} - {responseJson}"
                    );
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }

                // ⏳ Wait before retrying
                if (attempt < maxRetries)
                    await Task.Delay(delayMs);
            }

            // ❌ All retries failed
            throw new Exception("Zoho invoice email failed after retries", lastException);
        }

        */

        // ===================================================
        // SEND INVOICE EMAIL (AUTOMATIC)
        // ===================================================
        /*
        public async Task SendInvoiceAsync(string invoiceId)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();

            var url = $"invoices/{invoiceId}/email";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            request.Content = new StringContent(
                JsonConvert.SerializeObject(new
                {
                    send_from_org_email_id = true
                }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Zoho invoice email failed: {error}");
            }
        }*/
        /*public async Task SendInvoiceAsync(string invoiceId, string customerEmail)
        {
            var accessToken = await _tokenService.GetAccessTokenAsync();

            var url = $"invoices/{invoiceId}/email";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", accessToken);

            request.Content = new StringContent(
                JsonConvert.SerializeObject(new
                {
                    send_from_org_email_id = true,
                    to_mail_ids = new[] { customerEmail }
                }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Zoho invoice email failed: {responseJson}");
        }*/

    }
}

