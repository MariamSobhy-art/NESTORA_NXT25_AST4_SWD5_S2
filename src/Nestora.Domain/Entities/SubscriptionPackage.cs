using Nestora.Domain.Common;
using Nestora.Domain.Enums;

namespace Nestora.Domain.Entities;

public class SubscriptionPackage : BaseEntity
{
    public string Name { get; set; } = string.Empty; // e.g. Basic, Standard, Premium
    public string Description { get; set; } = string.Empty;
    public SubscriptionTier Tier { get; set; }
    public decimal Price { get; set; }
    public int MaxListings { get; set; }
    public int FeaturedListings { get; set; }
    public int DurationInDays { get; set; }
}
