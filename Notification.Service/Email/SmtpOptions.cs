namespace Notification.Service.Email;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 2525;
    public string FromName { get; init; } = "TaskFlow Notifications";
    public string FromAddress { get; init; } = "noreply@taskflow.local";
    public bool UseSsl { get; init; } = false;
    public string? UserName { get; init; }
    public string? Password { get; init; }
}