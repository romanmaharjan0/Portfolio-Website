using System.Net;
using System.Net.Mail;
using RomanPortfolio.Models;

namespace RomanPortfolio.Services;

public interface IEmailService
{
    Task<bool> SendContactNotificationAsync(ContactMessage message);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<bool> SendContactNotificationAsync(ContactMessage message)
    {
        var smtp = _config.GetSection("Smtp");
        var host = smtp["Host"];
        var user = smtp["User"];
        var appPassword = smtp["AppPassword"];
        var to = smtp["To"] ?? user;
        var fromName = smtp["FromName"] ?? "Portfolio Contact Form";
        var port = int.TryParse(smtp["Port"], out var p) ? p : 587;

        // If email isn't configured, quietly skip (the message is still saved to the DB).
        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(user) ||
            string.IsNullOrWhiteSpace(appPassword) ||
            string.IsNullOrWhiteSpace(to))
        {
            _logger.LogWarning("SMTP not configured — contact email skipped. Message saved to inbox only.");
            return false;
        }

        try
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(user!, fromName),
                Subject = $"[Portfolio] {message.Subject}",
                IsBodyHtml = false,
                Body =
                    $"New message from your portfolio contact form:\n\n" +
                    $"Name:    {message.Name}\n" +
                    $"Email:   {message.Email}\n" +
                    $"Subject: {message.Subject}\n" +
                    $"Sent:    {message.CreatedAt.ToLocalTime():dd MMM yyyy, HH:mm}\n\n" +
                    $"{message.Message}\n"
            };
            mail.To.Add(to);
            // So you can hit "Reply" and answer the visitor directly.
            mail.ReplyToList.Add(new MailAddress(message.Email, message.Name));

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true, // STARTTLS on port 587
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(user, appPassword)
            };

            await client.SendMailAsync(mail);

            _logger.LogInformation("Contact email sent to {To}.", to);
            return true;
        }
        catch (Exception ex)
        {
            // Never let an email failure break the contact form — the message is already saved.
            _logger.LogError(ex, "Failed to send contact email. Message is still saved to the inbox.");
            return false;
        }
    }
}
