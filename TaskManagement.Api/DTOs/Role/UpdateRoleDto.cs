using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs;

public record UpdateRoleDto(
    [property: Required, MaxLength(100)]
    string Name
);
