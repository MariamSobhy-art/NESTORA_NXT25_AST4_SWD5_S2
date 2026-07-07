using Nestora.Application.Common;
using Nestora.Application.DTOs.Subscription;

namespace Nestora.Application.Interfaces;

public interface ISubscriptionService
{
    Task<ApiResponse<IEnumerable<SubscriptionPackageDto>>> GetPackagesAsync();
    Task<ApiResponse<UserSubscriptionDto>> GetUserSubscriptionAsync(string userId);
    Task<ApiResponse<UserSubscriptionDto>> SubscribeAsync(string userId, int packageId);
    Task<ApiResponse<UserSubscriptionDto>> RenewSubscriptionAsync(string userId);
    Task<bool> HasActiveSubscriptionAsync(string userId);
    Task<bool> CanAddListingAsync(string userId);
}
