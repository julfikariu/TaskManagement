namespace TaskFlowAPI.DTOs;

public record CurrentUserDto(
    string Id,
    string Email,
    string? FullName,
    IList<string> Roles
);