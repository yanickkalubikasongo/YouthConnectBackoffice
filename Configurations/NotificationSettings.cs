namespace EquityYouthApp.Configurations
{
    public class NotificationSettings
    {
        public string BaseUrl { get; set; } = null!;
        public string NotificationsTemplatePath { get; set; } = null!;
        public string CryptoPublicKeyPath { get; set; } = null!;
        public string AppAuthHeaderName { get; set; } = null!;
        public string AppAuthHeaderValue { get; set; } = null!;
        public string AppNameHeaderName { get; set; } = null!;
        public string AppNameHeaderValue { get; set; } = null!;
        public int TimeoutSeconds { get; set; }
        public string Sender { get; set; } = null!;
        public string NotificationType { get; set; } = null!;
        public string Priority { get; set; } = null!;
        public string OtpTemplateCode { get; set; } = null!;
        public string DefaultLanguage { get; set; } = null!;
    }
}