namespace TaskFlowAPI.DTOs;

public record UserDto(
    string Id,
    string FullName,
    string Email,
    string UserName,
    IReadOnlyList<string> Roles
);
