namespace Nestora.Application.DTOs.Subscription;

public class UserSubscriptionDto
{
    public int Id { get; set; }
    public int SubscriptionPackageId { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
}
