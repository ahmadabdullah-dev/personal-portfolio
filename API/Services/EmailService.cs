namespace API.Services;

using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

public class EmailService : IEmailService
{
    private readonly EmailConfiguration _emailConfig;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailConfiguration> emailConfig,
        UserManager<IdentityUser> userManager,
        ILogger<EmailService> logger)
    {
        _emailConfig = emailConfig.Value;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string htmlContent)
    {
        var recipientDomain = GetDomain(to);

        _logger.LogInformation(
            "Sending email. Subject {Subject}, RecipientDomain {RecipientDomain}, SmtpServer {SmtpServer}",
            subject, recipientDomain, _emailConfig.SmtpServer);

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_emailConfig.From));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlContent };

        try
        {
            using var client = new SmtpClient();
            await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port, _emailConfig.EnableSsl);
            await client.AuthenticateAsync(_emailConfig.UserName, _emailConfig.Password);
            await client.SendAsync(FormatOptions.Default, message);
            await client.DisconnectAsync(true);

            _logger.LogInformation(
                "Email sent. Subject {Subject}, RecipientDomain {RecipientDomain}",
                subject, recipientDomain);
        }
        catch (AuthenticationException ex)
        {
            _logger.LogError(ex,
                "SMTP authentication failed for server {SmtpServer}. Check the email credentials",
                _emailConfig.SmtpServer);
            throw;
        }
        catch (SmtpCommandException ex)
        {
            _logger.LogError(ex,
                "SMTP server rejected the email. StatusCode {SmtpStatusCode}, Subject {Subject}",
                ex.StatusCode, subject);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to send email. Subject {Subject}, SmtpServer {SmtpServer}",
                subject, _emailConfig.SmtpServer);
            throw;
        }
    }

    public async Task SendCodeAsync(IdentityUser user, string emailSubject, string purpose, string? differentEmail = null)
    {
        _logger.LogInformation(
            "Generating verification code. UserId {UserId}, Purpose {Purpose}",
            user.Id, purpose);

        var code = await _userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, purpose);

        var html = $"<p>Your {emailSubject} code is: <strong>{code}</strong></p>";

        var targetEmail = differentEmail ?? user.Email!;

        await SendEmailAsync(targetEmail, emailSubject, html);

        _logger.LogInformation(
            "Verification code sent. UserId {UserId}, Purpose {Purpose}",
            user.Id, purpose);
    }

    private static string GetDomain(string email)
    {
        var at = email.LastIndexOf('@');
        return at >= 0 ? email[(at + 1)..] : "unknown";
    }
}