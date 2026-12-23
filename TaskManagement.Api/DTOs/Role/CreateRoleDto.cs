using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs;

public record CreateRoleDto(
    [property: Required, MaxLength(100)]
    string Name
);
