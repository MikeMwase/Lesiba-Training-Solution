using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Lesiba.TrainingSolution.Services;

/// <summary>
/// Sends ASP.NET Core Identity account emails through the configured SMTP server.
/// SMTP settings are supplied through environment variables on the hosting provider.
/// </summary>
public sealed class SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var host = configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
        var fromAddress = configuration["Email:FromAddress"] ?? "enquiriesthutotraining@gmail.com";
        var fromName = configuration["Email:FromName"] ?? "Lesiba Training Solution";

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(fromAddress))
        {
            logger.LogError("Password-reset email was requested, but SMTP host or sender address is not configured.");
            throw new InvalidOperationException(
                "Email delivery is not configured. Set the Email SMTP settings in the hosting environment.");
        }

        var port = int.TryParse(configuration["Email:SmtpPort"], out var configuredPort)
            ? configuredPort
            : 587;

        var enableSsl = !bool.TryParse(configuration["Email:EnableSsl"], out var ssl) || ssl;
        var username = configuration["Email:Username"] ?? "enquiriesthutotraining@gmail.com";
        var password = configuration["Email:Password"];

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName),
            Subject = subject,
            Body = htmlMessage,
            IsBodyHtml = true
        };
        message.To.Add(new MailAddress(email));

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Timeout = 30000
        };

        if (!string.IsNullOrWhiteSpace(username))
            client.Credentials = new NetworkCredential(username, password ?? string.Empty);

        await client.SendMailAsync(message);
        logger.LogInformation("Identity account email sent to {Recipient}.", email);
    }
}
