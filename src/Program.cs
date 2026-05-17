using BirthdayWisher.Models;
using BirthdayWisher.Services;

// In GitHub Actions GITHUB_WORKSPACE is the repo root; fall back to CWD for local runs
var workspacePath = Environment.GetEnvironmentVariable("GITHUB_WORKSPACE")
                    ?? Directory.GetCurrentDirectory();

var employeesFilePath = Path.Combine(workspacePath, "data", "employees.json");

// Templates are copied next to the executable by the .csproj build rule
var templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "BirthdayEmail.html");

// Read required environment variables — fail immediately if any are missing
var senderEmail  = GetRequiredEnv("SENDER_EMAIL");
var senderName   = GetRequiredEnv("SENDER_NAME");
var appPassword  = GetRequiredEnv("GMAIL_APP_PASSWORD");

var emailSettings = new EmailSettings
{
    SmtpHost    = "smtp.gmail.com",
    SmtpPort    = 587,              // STARTTLS port — Gmail rejects plain-text on 25
    SenderEmail = senderEmail,
    SenderName  = senderName,
    AppPassword = appPassword
};

var employeeService = new EmployeeService(employeesFilePath);
var emailService    = new EmailService(emailSettings, templatePath);

var birthdayPeople = employeeService.GetTodaysBirthdays();

if (birthdayPeople.Count == 0)
{
    Console.WriteLine("🎈 No birthdays today. All done!");
    return;
}

Console.WriteLine($"🎂 Found {birthdayPeople.Count} birthday(s) today.");

foreach (var person in birthdayPeople)
{
    Console.WriteLine($"🎂 Processing: {person.Name} <{person.Email}> — {person.TeamName}");

    try
    {
        var teammates = employeeService.GetTeammates(person);
        await emailService.SendBirthdayEmailAsync(person, teammates);
        var ccInfo = teammates.Count > 0
            ? $"CC'd {teammates.Count} teammate(s)"
            : "no teammates to CC";
        Console.WriteLine($"✅ Email sent to {person.Name} ({ccInfo})");
    }
    catch (Exception ex)
    {
        // One failure must not prevent wishes for other birthday people
        Console.WriteLine($"❌ Failed to send email to {person.Name}: {ex.Message}");
    }
}

// Helper: read env var and throw a human-readable error if it's missing
static string GetRequiredEnv(string name)
{
    var value = Environment.GetEnvironmentVariable(name);
    if (string.IsNullOrWhiteSpace(value))
        throw new InvalidOperationException(
            $"Required environment variable '{name}' is not set. " +
            $"Add it to GitHub Secrets (Settings → Secrets → Actions).");
    return value;
}
