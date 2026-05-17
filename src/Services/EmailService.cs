using BirthdayWisher.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Scriban;
using Scriban.Runtime;

namespace BirthdayWisher.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly string _templatePath;

    public EmailService(EmailSettings settings, string templatePath)
    {
        _settings = settings;
        _templatePath = templatePath;
    }

    public async Task SendBirthdayEmailAsync(Employee birthdayPerson, List<Employee> teammates)
    {
        if (teammates.Count == 0)
            Console.WriteLine($"⚠️  {birthdayPerson.Name} has no teammates — sending a solo birthday email (no CC).");

        // Load and parse the Scriban HTML template from disk
        var templateText = await File.ReadAllTextAsync(_templatePath);
        var template = Template.Parse(templateText);

        if (template.HasErrors)
            throw new InvalidOperationException(
                $"Template parse errors: {string.Join("; ", template.Messages)}");

        // ScriptObject is the Scriban variable bag — keys become template variable names
        var scriptObject = new ScriptObject();
        scriptObject["name"]        = birthdayPerson.Name;
        scriptObject["team_name"]   = birthdayPerson.TeamName;
        scriptObject["department"]  = birthdayPerson.Department;
        scriptObject["role"]        = birthdayPerson.Role;
        scriptObject["sent_date"]   = DateTime.Today.ToString("MMMM dd, yyyy");

        // Build the team_members array so the template can loop over it
        var teamMembersArray = new ScriptArray();
        foreach (var teammate in teammates)
        {
            var memberObj = new ScriptObject();
            memberObj["name"] = teammate.Name;
            memberObj["role"] = teammate.Role;
            teamMembersArray.Add(memberObj);
        }
        scriptObject["team_members"] = teamMembersArray;

        var context = new TemplateContext();
        context.PushGlobal(scriptObject);

        var htmlBody = await template.RenderAsync(context);

        // Build the MIME email message
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
        message.To.Add(new MailboxAddress(birthdayPerson.Name, birthdayPerson.Email));

        // CC every teammate so the whole team sees the wish
        foreach (var teammate in teammates)
            message.Cc.Add(new MailboxAddress(teammate.Name, teammate.Email));

        message.Subject = $"🎂 Happy Birthday, {birthdayPerson.Name}!";

        // BodyBuilder creates a multipart/alternative with both HTML and plain-text fallback
        var textBody = teammates.Count > 0
            ? $"Happy Birthday, {birthdayPerson.Name}! " +
              $"Wishing you a wonderful day from your {birthdayPerson.TeamName} team!"
            : $"Happy Birthday, {birthdayPerson.Name}! " +
              $"Wishing you a fantastic day — you deserve every bit of it!";

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = htmlBody,
            TextBody = textBody
        };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();

        // Skip CRL revocation checks — these fail on networks that block certificate authority endpoints
        client.CheckCertificateRevocation = false;

        // Port 587 with STARTTLS upgrades the plain connection to TLS before credentials are sent
        await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls);

        // Gmail requires the full email address as the SMTP username
        await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword);

        await client.SendAsync(message);

        // Send QUIT command so Gmail records a clean session end
        await client.DisconnectAsync(quit: true);
    }
}
