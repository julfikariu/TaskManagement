using MassTransit;
using Notification.Service.Email;
using System.Net;
using TaskManagement.Contracts.Events;

namespace Notification.Service.Consumers;

public sealed class TaskAssignedConsumer : IConsumer<TaskAssignedEvent>
{
    private readonly ILogger<TaskAssignedConsumer> _logger;
    private readonly IEmailSender _emailSender;

    public TaskAssignedConsumer(IEmailSender emailSender, ILogger<TaskAssignedConsumer> logger)
    {
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TaskAssignedEvent> context)
    {
        var msg = context.Message;

        var safeTitle = WebUtility.HtmlEncode(msg.TaskTitle);
        var safeAssignee = WebUtility.HtmlEncode(msg.AssigneeName);
        var safeAssignedBy = WebUtility.HtmlEncode(msg.AssignedBy);

        var subject = $"New Task Assigned: {msg.TaskTitle} (#{msg.TaskId})";
        var htmlBody = $"""
            <p>Hi {safeAssignee},</p>
            <p><strong>{safeAssignedBy}</strong> has assigned you a new task.</p>
            <ul>
              <li><strong>Task ID:</strong> {msg.TaskId}</li>
              <li><strong>Title:</strong> {safeTitle}</li>
              <li><strong>Assigned At (UTC):</strong> {msg.AssignedAtUtc:yyyy-MM-dd HH:mm}</li>
            </ul>
            <p>Event ID: <code>{msg.EventId}</code></p>
            """;

        await _emailSender.SendAsync(
            toEmail: msg.AssigneeEmail,
            toName: msg.AssigneeName,
            subject: subject,
            htmlBody: htmlBody,
            cancellationToken: context.CancellationToken);
    }
}