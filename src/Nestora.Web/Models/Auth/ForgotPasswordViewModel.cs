using System.ComponentModel.DataAnnotations;

namespace Nestora.Web.Models.Auth;

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
