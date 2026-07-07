namespace Nestora.Web.Models.Profile;

public class UserProfileViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? ProfileImageUrl { get; set; }
    public List<string> Roles { get; set; } = new();
    public string? NationalIdNumber { get; set; }
    public string? NationalIdImageUrl { get; set; }
    public int? VerificationStatus { get; set; }
}
