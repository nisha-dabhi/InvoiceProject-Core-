using System.ComponentModel.DataAnnotations;

namespace InvoiceProject.DTO
{
    public class SettingsDTO
    {

    public class UserSettingsDto
    {
        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
            public string? OldPassword { get; set; }
            public string? NewPassword { get; set; }
        }

    public class CompanySettingsDto
    {
        [Required] public string CompanyName { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Address { get; set; } = string.Empty;
    }
}
}
