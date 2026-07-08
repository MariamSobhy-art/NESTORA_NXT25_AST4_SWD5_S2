using Nestora.Domain.Enums;

namespace Nestora.Application.DTOs.Subscription;

public class SubscriptionPackageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public SubscriptionTier Tier { get; set; }
    public decimal Price { get; set; }
    public int MaxListings { get; set; }
    public int FeaturedListings { get; set; }
    public int DurationInDays { get; set; }
}
