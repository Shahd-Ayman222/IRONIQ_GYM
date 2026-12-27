using System.Net;
using System.Net.Mail;
using Gym.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Gym.Infrastructure;

public class SmtpEmailSender(IConfiguration config, ILogger<SmtpEmailSender> log) : IEmailSender
{
    public void Send(string to, string subject, string body) => _ = Task.Run(() => SendAsync(to, subject, body));

    private async Task SendAsync(string to, string subject, string body)
    {
        // For local testing only: prints the message (with the code) in the console.
        if (config["Email:LogCodes"] == "true") log.LogWarning("Email to {To}: {Body}", to, body);

        var user = config["Email:User"];
        var password = config["Email:Password"];
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
        {
            log.LogWarning("Email not sent: set Email:User and Email:Password.");
            return;
        }
        try
        {
            using var client = new SmtpClient(config["Email:Host"] ?? "smtp.gmail.com",
                int.TryParse(config["Email:Port"], out var port) ? port : 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(user, password)
            };
            using var message = new MailMessage(new MailAddress(user, "IRONIQ"), new MailAddress(to))
            {
                Subject = subject, Body = body
            };
            await client.SendMailAsync(message);
        }
        catch (Exception e)
        {
            log.LogError(e, "Email to {To} failed.", to);
        }
    }
}
