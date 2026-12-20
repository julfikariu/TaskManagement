namespace TaskManagement.Contracts.Events;

public sealed record TaskAssignedEvent(
    Guid EventId,
    int TaskId,
    string TaskTitle,
    string AssigneeName,
    string AssigneeEmail,
    string AssignedBy,
    DateTime AssignedAtUtc
);