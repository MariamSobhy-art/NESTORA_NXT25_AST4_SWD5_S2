using Nestora.Application.DTOs.Subscription;

namespace Nestora.Web.Models.Subscription;

public class SubscriptionIndexViewModel
{
    public UserSubscriptionDto? CurrentSubscription { get; set; }
    public IEnumerable<SubscriptionPackageDto> Packages { get; set; } = new List<SubscriptionPackageDto>();
}
