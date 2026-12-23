using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs;

public record CreateUserDto
{
    [Required]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; init; } = string.Empty;

    [Required, Compare(nameof(Password))]
    public string ConfirmPassword { get; init; } = string.Empty;

    public IReadOnlyList<string>? Roles { get; init; }
}
