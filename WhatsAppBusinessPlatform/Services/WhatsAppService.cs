
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace WhatsAppBusinessPlatform.Services
{
    public class WhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WhatsAppService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> SendTemplateAsync(
            string recipient,
            string templateName,
            string languageCode,
            params string[] bodyParameters)
        {
            var version = _configuration["WhatsApp:GraphApiVersion"];
            var phoneNumberId = _configuration["WhatsApp:PhoneNumberId"];
            var accessToken = _configuration["WhatsApp:AccessToken"];

            if (string.IsNullOrWhiteSpace(version) ||
                string.IsNullOrWhiteSpace(phoneNumberId) ||
                string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException(
                    "WhatsApp configuration is incomplete.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", accessToken);

            var parameters = bodyParameters.Select(value => new
            {
                type = "text",
                text = value
            }).ToArray();

            var requestBody = new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = recipient,
                type = "template",
                template = new
                {
                    name = templateName,
                    language = new
                    {
                        code = languageCode
                    },
                    components = bodyParameters.Length == 0
                        ? null
                        : new[]
                        {
                            new
                            {
                                type = "body",
                                parameters
                            }
                        }
                }
            };

            var url = $"https://graph.facebook.com/{version}/{phoneNumberId}/messages";

            using var response = await _httpClient.PostAsJsonAsync(
                url, requestBody);

            var responseContent =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"WhatsApp API error ({(int)response.StatusCode}): " +
                    responseContent);
            }

            return responseContent;
        }
    }
}
