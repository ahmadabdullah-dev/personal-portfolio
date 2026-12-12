using API.Common.Configurations;
using API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MimeKit;
using NSubstitute;

namespace API_Tests;

public class EmailServiceTests
{
    private const string InvalidAddress = "user@";

    private readonly UserManager<IdentityUser> _userManager;
    private readonly EmailService _sut;

    public EmailServiceTests()
    {
        var store = Substitute.For<IUserStore<IdentityUser>>();
        _userManager = Substitute.For<UserManager<IdentityUser>>(
            store, null, null, null, null, null, null, null, null);

        var config = Options.Create(new EmailConfiguration
        {
            From = "noreply@example.com",
            SmtpServer = "127.0.0.1",
            Port = 1,
            EnableSsl = false,
            UserName = "user",
            Password = "password"
        });

        _sut = new EmailService(config, _userManager, NullLogger<EmailService>.Instance);
    }

    [Fact]
    public async Task SendEmailAsync_Throws_WhenRecipientAddressIsInvalid()
    {
        await Assert.ThrowsAsync<ParseException>(() =>
            _sut.SendEmailAsync(InvalidAddress, "Subject", "<p>Hi</p>"));
    }

    [Fact]
    public async Task SendEmailAsync_Rethrows_WhenSmtpIsUnreachable()
    {
        await Assert.ThrowsAnyAsync<Exception>(() =>
            _sut.SendEmailAsync("user@example.com", "Subject", "<p>Hi</p>"));
    }

    [Fact]
    public async Task SendCodeAsync_RequestsTokenForThePurpose()
    {
        var user = new IdentityUser { Id = "user-1", Email = "user@example.com" };

        _userManager
            .GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "LoginConfirmation")
            .Returns("123456");

        await Assert.ThrowsAnyAsync<Exception>(() =>
            _sut.SendCodeAsync(user, "Login Confirmation", "LoginConfirmation"));

        await _userManager.Received(1)
            .GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "LoginConfirmation");
    }

    [Fact]
    public async Task SendCodeAsync_UsesDifferentEmail_WhenProvided()
    {
        var user = new IdentityUser { Id = "user-1", Email = "old@example.com" };

        _userManager
            .GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "ChangeEmail")
            .Returns("123456");

        await Assert.ThrowsAsync<ParseException>(() =>
            _sut.SendCodeAsync(user, "Change Email", "ChangeEmail", InvalidAddress));
    }
}