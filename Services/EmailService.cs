using System.Net;
using System.Net.Mail;

namespace EquityYouthApp.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        // Envoie un email simple
        public async Task<bool> SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = false)
        {
            return await SendEmailInternalAsync(to, subject, body, isHtml, null, null);
        }

        /// Envoie un email avec pièce jointe
        public async Task<bool> SendEmailWithAttachmentAsync(
            string to,
            string subject,
            string body,
            byte[] attachmentData,
            string attachmentName,
            bool isHtml = false)
        {
            return await SendEmailInternalAsync(
                to,
                subject,
                body,
                isHtml,
                attachmentData,
                attachmentName);
        }

        /// Méthode interne qui gère l'envoi d'email
        private async Task<bool> SendEmailInternalAsync(
            string to,
            string subject,
            string body,
            bool isHtml,
            byte[]? attachmentData,
            string? attachmentName)
        {
            var from = _configuration["EmailConfiguration:From"];
            var smtpServer = _configuration["EmailConfiguration:SmtpServer"];
            var portStr = _configuration["EmailConfiguration:Port"];
            var username = _configuration["EmailConfiguration:Username"];
            var password = _configuration["EmailConfiguration:Password"];

            if (string.IsNullOrWhiteSpace(from) ||
                string.IsNullOrWhiteSpace(smtpServer) ||
                string.IsNullOrWhiteSpace(portStr))
            {
                throw new InvalidOperationException("Configuration EmailConfiguration manquante ou invalide");
            }

            if (!int.TryParse(portStr, out int port))
                throw new InvalidOperationException("Port SMTP invalide");

            try
            {
                using var smtp = new SmtpClient(smtpServer, port)
                {
                    EnableSsl = false
                };

                if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
                {
                    smtp.Credentials = new NetworkCredential(username, password);
                }

                using var mail = new MailMessage
                {
                    From = new MailAddress(from),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };

                mail.To.Add(to);

                // pièce jointe
                if (attachmentData != null && attachmentData.Length > 0 && !string.IsNullOrWhiteSpace(attachmentName))
                {
                    var stream = new MemoryStream(attachmentData);
                    var attachment = new Attachment(
                        stream,
                        attachmentName,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

                    mail.Attachments.Add(attachment);
                }

              //  Console.WriteLine($"Envoi email à {to} | taille pièce jointe: {attachmentData?.Length ?? 0}");

                await smtp.SendMailAsync(mail);

                Serilog.Log.Logger
                    .ForContext("notification", true)
                    .Information("Email envoyé à {To} | Sujet: {Subject}", to, subject);

                return true;
            }
            catch (SmtpException smtpEx)
            {
                Serilog.Log.Logger
                    .ForContext("notification", true)
                    .Error(smtpEx, "Erreur email lors de l'envoi à {To} : {ErrorMessage}", to, smtpEx.Message);

                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Logger
                    .ForContext("notification", true)
                    .Error(ex, "Erreur email lors de l'envoi à {To} : {ErrorMessage}", to, ex.Message);

                return false;
            }
        }
    }
}