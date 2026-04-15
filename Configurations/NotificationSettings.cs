namespace EquityYouthApp.Configurations
{
    public class NotificationSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string NotificationsTemplatePath { get; set; } = string.Empty;
        public string CryptoPublicKeyPath { get; set; } = string.Empty;
        public string AppAuthHeaderName { get; set; } = string.Empty;
        public string AppAuthHeaderValue { get; set; } = string.Empty;
        public string AppNameHeaderName { get; set; } = string.Empty;
        public string AppNameHeaderValue { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; }
        public string Sender { get; set; } = string.Empty;
        public string NotificationType { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string OtpTemplateCode { get; set; } = string.Empty;
        public string DefaultLanguage { get; set; } = string.Empty;
    }
}