using System.Text.Json.Serialization;
using Serilog;
 
namespace EquityYouthApp.Services
{
    public class NotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
 
        public NotificationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
 
        public async Task<(bool Success, string Message)> SendAsync(string recipient, string content, string? language)
        {
            if (string.IsNullOrWhiteSpace(recipient))
                return (false, "Recipient is required.");

            try
            {
                var request = new NotificationTemplateRequest
                {
                    TemplateCode = _configuration["NotificationService:OtpTemplateCode"]!,
                    NotificationType = _configuration["NotificationService:NotificationType"]!,
                    Priority = _configuration["NotificationService:Priority"]!,
                    Recipient = recipient,
                    Sender = _configuration["NotificationService:Sender"]!,
                    Language = string.IsNullOrWhiteSpace(language) ? _configuration["NotificationService:DefaultLanguage"]! : language,
                    Tokens = new Dictionary<string, string>
                    {
                        ["OTP"] = content
                    }/*,
                    AttachmentIds = new List<int>()*/
                };

                var baseUrl = _configuration["NotificationService:BaseUrl"]!;
                var path = _configuration["NotificationService:NotificationsTemplatePath"]!;
                var requestUri = new Uri(new Uri(baseUrl), path);

                using var postRequest = new HttpRequestMessage(HttpMethod.Post, requestUri)
                {
                    Content = JsonContent.Create(request)
                };

                AddAuthHeaders(postRequest);

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(100));

                HttpResponseMessage response;
                string responseBody = "";

                try
                {
                    response = await _httpClient.SendAsync(postRequest, cts.Token);
                    responseBody = await response.Content.ReadAsStringAsync(cts.Token);
                }
                catch (TaskCanceledException ex)
                {
                    Log.Error(ex, "Notification timeout calling {Url}", requestUri);

                    return (false,
                        $"TIMEOUT: NotificationService took more than 30s | URL: {requestUri} | Inner: {ex.InnerException?.Message ?? ex.Message}");
                }
                catch (HttpRequestException ex)
                {
                    Log.Error(ex, "HTTP error calling NotificationService");

                    return (false,
                        $"HTTP REQUEST ERROR: {ex.Message} | URL: {requestUri}");
                }

                if (!response.IsSuccessStatusCode)
                {
                    Log.Error("Notification failed: {Status} {Body}",
                        response.StatusCode,
                        responseBody);

                    return (false,
                        $"HTTP {(int)response.StatusCode} ({response.StatusCode}) | Body: {responseBody}");
                }

                return (true, "Message notification sent.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unexpected NotificationService error");

                return (false,
                    $"UNEXPECTED ERROR: {ex.Message}");
            }
        }
 
        private void AddAuthHeaders(HttpRequestMessage request)
        {
            if (!string.IsNullOrWhiteSpace(_configuration["NotificationService:AppAuthHeaderName"]!) && !string.IsNullOrWhiteSpace(_configuration["NotificationService:AppAuthHeaderValue"]!))
            {
                request.Headers.Remove(_configuration["NotificationService:AppAuthHeaderName"]!);
                request.Headers.TryAddWithoutValidation(_configuration["NotificationService:AppAuthHeaderName"]!, _configuration["NotificationService:AppAuthHeaderValue"]!);
            }
 
            if (!string.IsNullOrWhiteSpace(_configuration["NotificationService:AppNameHeaderName"]!) && !string.IsNullOrWhiteSpace(_configuration["NotificationService:AppNameHeaderValue"]!))
            {
                request.Headers.Remove(_configuration["NotificationService:AppNameHeaderName"]!);
                request.Headers.TryAddWithoutValidation(_configuration["NotificationService:AppNameHeaderName"]!, _configuration["NotificationService:AppNameHeaderValue"]!);
            }
        }
 
        private sealed class NotificationTemplateRequest
        {
            [JsonPropertyName("templateCode")]
            public string TemplateCode { get; set; } = string.Empty;
 
            [JsonPropertyName("notificationType")]
            public string NotificationType { get; set; } = string.Empty;
 
            [JsonPropertyName("priority")]
            public string Priority { get; set; } = string.Empty;
 
            [JsonPropertyName("recipient")]
            public string Recipient { get; set; } = string.Empty;
 
            [JsonPropertyName("sender")]
            public string Sender { get; set; } = string.Empty;
 
            [JsonPropertyName("language")]
            public string Language { get; set; } = string.Empty;
 
            [JsonPropertyName("publicKeyId")]
            public string PublicKeyId { get; set; } = string.Empty;
 
            [JsonPropertyName("tokens")]
            public Dictionary<string, string> Tokens { get; set; } = new();
 
            [JsonPropertyName("attachmentIds")]
            public List<int> AttachmentIds { get; set; } = new();
        }
    }
}
 