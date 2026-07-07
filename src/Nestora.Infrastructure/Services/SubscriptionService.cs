using AutoMapper;
using Nestora.Application.Common;
using Nestora.Application.DTOs.Subscription;
using Nestora.Application.Interfaces;
using Nestora.Domain.Entities;
using Nestora.Domain.Interfaces;
using Nestora.Domain.Enums;

namespace Nestora.Infrastructure.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SubscriptionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<IEnumerable<SubscriptionPackageDto>>> GetPackagesAsync()
    {
        var packages = await _unitOfWork.Repository<SubscriptionPackage>().GetAllAsync();
        var dtos = _mapper.Map<IEnumerable<SubscriptionPackageDto>>(packages);
        return ApiResponse<IEnumerable<SubscriptionPackageDto>>.Success(dtos, "Subscription packages retrieved successfully.");
    }

    public async Task<ApiResponse<UserSubscriptionDto>> GetUserSubscriptionAsync(string userId)
    {
        var subscriptions = await _unitOfWork.Repository<UserSubscription>()
            .FindAsync(s => s.UserId == userId);

        var activeOrLast = subscriptions
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefault();

        if (activeOrLast == null)
            return ApiResponse<UserSubscriptionDto>.Failure("No subscriptions found for this user.");

        // Explicitly load the package if needed, otherwise it's seeded and queryable.
        // In our generic repo, we find by predicate. Let's retrieve it and set package properties.
        var package = await _unitOfWork.Repository<SubscriptionPackage>().GetByIdAsync(activeOrLast.SubscriptionPackageId);
        if (package != null)
        {
            activeOrLast.SubscriptionPackage = package;
        }

        var dto = _mapper.Map<UserSubscriptionDto>(activeOrLast);
        return ApiResponse<UserSubscriptionDto>.Success(dto, "User subscription retrieved successfully.");
    }

    public async Task<ApiResponse<UserSubscriptionDto>> SubscribeAsync(string userId, int packageId)
    {
        var package = await _unitOfWork.Repository<SubscriptionPackage>().GetByIdAsync(packageId);
        if (package == null)
            return ApiResponse<UserSubscriptionDto>.Failure("Subscription package not found.");

        // Check if user has an active subscription. If so, fail or suggest renew.
        var activeSub = await GetActiveUserSubscriptionInternalAsync(userId);
        if (activeSub != null)
            return ApiResponse<UserSubscriptionDto>.Failure("User already has an active subscription. Please renew or wait for expiry.");

        var newSubscription = new UserSubscription
        {
            UserId = userId,
            SubscriptionPackageId = package.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(package.DurationInDays)
        };

        await _unitOfWork.Repository<UserSubscription>().AddAsync(newSubscription);
        await _unitOfWork.CompleteAsync();

        newSubscription.SubscriptionPackage = package;
        var dto = _mapper.Map<UserSubscriptionDto>(newSubscription);
        return ApiResponse<UserSubscriptionDto>.Success(dto, "Subscription activated successfully.");
    }

    public async Task<ApiResponse<UserSubscriptionDto>> RenewSubscriptionAsync(string userId)
    {
        var subscriptions = await _unitOfWork.Repository<UserSubscription>().FindAsync(s => s.UserId == userId);
        var lastSub = subscriptions.OrderByDescending(s => s.EndDate).FirstOrDefault();

        if (lastSub == null)
            return ApiResponse<UserSubscriptionDto>.Failure("No subscription to renew. Please subscribe to a package first.");

        var package = await _unitOfWork.Repository<SubscriptionPackage>().GetByIdAsync(lastSub.SubscriptionPackageId);
        if (package == null)
            return ApiResponse<UserSubscriptionDto>.Failure("Subscription package not found.");

        // If active, extend from EndDate. If expired, extend from UtcNow.
        var baseDate = lastSub.EndDate > DateTime.UtcNow ? lastSub.EndDate : DateTime.UtcNow;

        var renewedSubscription = new UserSubscription
        {
            UserId = userId,
            SubscriptionPackageId = lastSub.SubscriptionPackageId,
            StartDate = baseDate,
            EndDate = baseDate.AddDays(package.DurationInDays)
        };

        await _unitOfWork.Repository<UserSubscription>().AddAsync(renewedSubscription);
        await _unitOfWork.CompleteAsync();

        renewedSubscription.SubscriptionPackage = package;
        var dto = _mapper.Map<UserSubscriptionDto>(renewedSubscription);
        return ApiResponse<UserSubscriptionDto>.Success(dto, "Subscription renewed successfully.");
    }

    public async Task<bool> HasActiveSubscriptionAsync(string userId)
    {
        var activeSub = await GetActiveUserSubscriptionInternalAsync(userId);
        return activeSub != null;
    }

    public async Task<bool> CanAddListingAsync(string userId)
    {
        var activeSub = await GetActiveUserSubscriptionInternalAsync(userId);
        if (activeSub == null)
            return false;

        // Retrieve subscription package details
        var package = await _unitOfWork.Repository<SubscriptionPackage>().GetByIdAsync(activeSub.SubscriptionPackageId);
        if (package == null)
            return false;

        // Count active listings of the user
        var activeListingsCount = await _unitOfWork.Repository<PropertyListing>()
            .CountAsync(p => p.OwnerId == userId && (p.Status == ListingStatus.Active || p.Status == ListingStatus.Paused));

        return activeListingsCount < package.MaxListings;
    }

    private async Task<UserSubscription?> GetActiveUserSubscriptionInternalAsync(string userId)
    {
        var now = DateTime.UtcNow;
        var subscriptions = await _unitOfWork.Repository<UserSubscription>()
            .FindAsync(s => s.UserId == userId && s.StartDate <= now && s.EndDate >= now);

        return subscriptions.FirstOrDefault();
    }
}
