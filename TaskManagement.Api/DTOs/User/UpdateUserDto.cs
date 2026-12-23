using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs;

public record UpdateUserDto
{
    [Required]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    public IReadOnlyList<string>? Roles { get; init; }
}
