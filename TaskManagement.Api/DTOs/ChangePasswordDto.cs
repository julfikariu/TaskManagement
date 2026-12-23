using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.DTOs
{
    public class ChangePasswordDto : IValidatableObject
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        public string ConfirmNewPassword { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.Equals(NewPassword, ConfirmNewPassword, StringComparison.Ordinal))
            {
                yield return new ValidationResult(
                    "The new password and confirmation password must match.",
                    [nameof(ConfirmNewPassword)]);
            }
        }
    }
}
