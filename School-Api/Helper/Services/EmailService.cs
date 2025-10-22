using MailKit.Net.Smtp;
using MimeKit;
namespace SchoolApi.Helper.Services;
public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendPasswordResetEmailAsync(string username,string email, string newPassword)
    {
        var emailMessage = new MimeMessage();

        emailMessage.From.Add(new MailboxAddress("MSP Software", _configuration["EmailSettings:From"]));
        emailMessage.To.Add(new MailboxAddress("", email));
        emailMessage.Subject = "Password Reset Notification";

        emailMessage.Body = new TextPart("html")
        {
            Text = $"<p>Dear User,</p>" +
                   $"<p>Your password has been successfully reset. Your new password is:</p>" +
                   $"<p><strong>Username: {username}</strong></p>" +
                   $"<p><strong>Password: {newPassword}</strong></p>" +
                   $"<p>Please login and change it to a password of your choice.</p>" +
                   $"<p>Regards,<br>MSP Sofware Team</p>"
        };

        using (var client = new SmtpClient())
        {
            await client.ConnectAsync(_configuration["EmailSettings:SmtpHost"], int.Parse(_configuration["EmailSettings:SmtpPort"]), true);
            await client.AuthenticateAsync(_configuration["EmailSettings:Username"], _configuration["EmailSettings:Password"]);
            await client.SendAsync(emailMessage);
            await client.DisconnectAsync(true);
        }
    }
}
