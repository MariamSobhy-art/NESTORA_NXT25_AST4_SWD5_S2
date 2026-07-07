using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Nestora.Application.Common;
using Nestora.Application.DTOs.Property;
using Nestora.Application.Interfaces;
using Nestora.Domain.Entities;
using Nestora.Domain.Enums;
using Nestora.Domain.Interfaces;
using Nestora.Infrastructure.Data;

namespace Nestora.Infrastructure.Services;

public class PropertyService : IPropertyService
{
    private readonly NestoraDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IMapper _mapper;

    public PropertyService(
        NestoraDbContext context,
        IUnitOfWork unitOfWork,
        IFileService fileService,
        ISubscriptionService subscriptionService,
        IMapper mapper)
    {
        _context = context;
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _subscriptionService = subscriptionService;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PropertyListingDto>> CreateListingAsync(string ownerId, CreateListingDto dto, List<IFormFile> images)
    {
        // 1. Verify user is owner and verified
        var user = await _context.Users.FindAsync(ownerId);
        if (user == null)
            return ApiResponse<PropertyListingDto>.Failure("User not found.");

        if (user.VerificationStatus != VerificationStatus.Approved)
            return ApiResponse<PropertyListingDto>.Failure("Owner identity verification is required before listing properties.");

        // 2. Verify active subscription and limit
        var hasActiveSub = await _subscriptionService.HasActiveSubscriptionAsync(ownerId);
        if (!hasActiveSub)
            return ApiResponse<PropertyListingDto>.Failure("An active subscription is required to publish listings.");

        var canAdd = await _subscriptionService.CanAddListingAsync(ownerId);
        if (!canAdd)
            return ApiResponse<PropertyListingDto>.Failure("You have reached the maximum number of listings allowed by your subscription plan.");

        // 3. Verify images count (min 3, max 20)
        if (images == null || images.Count < 3 || images.Count > 20)
            return ApiResponse<PropertyListingDto>.Failure("Property listing must have between 3 and 20 images.");

        // 4. Map DTO to entity
        var listing = _mapper.Map<PropertyListing>(dto);
        listing.OwnerId = ownerId;
        listing.Status = ListingStatus.Active;
        listing.ExpiryDate = DateTime.UtcNow.AddDays(30);

        // Check if package allows featured
        var subs = await _context.UserSubscriptions
            .Include(us => us.SubscriptionPackage)
            .Where(us => us.UserId == ownerId && us.StartDate <= DateTime.UtcNow && us.EndDate >= DateTime.UtcNow)
            .ToListAsync();
        var activeSub = subs.FirstOrDefault();
        if (activeSub != null && activeSub.SubscriptionPackage.FeaturedListings > 0)
        {
            // If they have featured slots remaining, make it featured
            var featuredCount = await _context.PropertyListings.CountAsync(p => p.OwnerId == ownerId && p.IsFeatured && p.Status == ListingStatus.Active);
            if (featuredCount < activeSub.SubscriptionPackage.FeaturedListings)
            {
                listing.IsFeatured = true;
            }
        }

        // 5. Handle image uploads
        for (int i = 0; i < images.Count; i++)
        {
            var file = images[i];
            var imageUrl = await _fileService.UploadFileAsync(file, "properties");
            listing.Images.Add(new PropertyImage
            {
                ImageUrl = imageUrl,
                IsMain = i == 0 // First image is main by default
            });
        }

        // 6. Handle Student Housing Beds initialization
        if (listing.PropertyTypeId == 5)
        {
            listing.GenderAssignment = dto.GenderAssignment ?? GenderAssignment.Unassigned;
            listing.SharingType = dto.SharingType ?? SharingType.Shared;
            listing.NearbyUniversity = dto.NearbyUniversity;
            listing.Utilities = dto.Utilities;

            foreach (var bedDto in dto.Beds)
            {
                listing.Beds.Add(new StudentHousingBed
                {
                    BedNumber = bedDto.BedNumber,
                    BedPrice = bedDto.BedPrice,
                    IsAvailable = true
                });
            }
        }
        else
        {
            listing.GenderAssignment = null;
            listing.SharingType = null;
            listing.NearbyUniversity = null;
            listing.Utilities = null;
            listing.Beds.Clear();
        }

        // Save
        await _context.PropertyListings.AddAsync(listing);
        await _context.SaveChangesAsync();

        // Explicitly load properties for mapper
        await _context.Entry(listing).Reference(l => l.PropertyCategory).LoadAsync();
        await _context.Entry(listing).Reference(l => l.PropertyType).LoadAsync();
        await _context.Entry(listing).Reference(l => l.Owner).LoadAsync();

        var resultDto = _mapper.Map<PropertyListingDto>(listing);
        return ApiResponse<PropertyListingDto>.Success(resultDto, "Listing created successfully.");
    }

    public async Task<ApiResponse<PropertyListingDto>> UpdateListingAsync(int listingId, string ownerId, UpdateListingDto dto)
    {
        var listing = await _context.PropertyListings
            .Include(l => l.Images)
            .Include(l => l.Beds)
            .FirstOrDefaultAsync(l => l.Id == listingId);

        if (listing == null)
            return ApiResponse<PropertyListingDto>.Failure("Property listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<PropertyListingDto>.Failure("Unauthorized. You do not own this listing.");

        // Map values
        _mapper.Map(dto, listing);
        listing.UpdatedAt = DateTime.UtcNow;

        // Handle Beds if Student Housing
        if (listing.PropertyTypeId == 5)
        {
            listing.GenderAssignment = dto.GenderAssignment ?? GenderAssignment.Unassigned;
            listing.SharingType = dto.SharingType ?? SharingType.Shared;
            listing.NearbyUniversity = dto.NearbyUniversity;
            listing.Utilities = dto.Utilities;

            // Remove existing beds and add updated ones
            _context.StudentHousingBeds.RemoveRange(listing.Beds);
            listing.Beds.Clear();

            foreach (var bedDto in dto.Beds)
            {
                listing.Beds.Add(new StudentHousingBed
                {
                    BedNumber = bedDto.BedNumber,
                    BedPrice = bedDto.BedPrice,
                    IsAvailable = true
                });
            }
        }
        else
        {
            listing.GenderAssignment = null;
            listing.SharingType = null;
            listing.NearbyUniversity = null;
            listing.Utilities = null;
            _context.StudentHousingBeds.RemoveRange(listing.Beds);
            listing.Beds.Clear();
        }

        _context.PropertyListings.Update(listing);
        await _context.SaveChangesAsync();

        await _context.Entry(listing).Reference(l => l.PropertyCategory).LoadAsync();
        await _context.Entry(listing).Reference(l => l.PropertyType).LoadAsync();
        await _context.Entry(listing).Reference(l => l.Owner).LoadAsync();

        var resultDto = _mapper.Map<PropertyListingDto>(listing);
        return ApiResponse<PropertyListingDto>.Success(resultDto, "Listing updated successfully.");
    }

    public async Task<ApiResponse<string>> DeleteListingAsync(int listingId, string ownerId)
    {
        var listing = await _context.PropertyListings
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == listingId);

        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        // Delete files from storage
        foreach (var img in listing.Images)
        {
            _fileService.DeleteFile(img.ImageUrl);
        }

        _context.PropertyListings.Remove(listing);
        await _context.SaveChangesAsync();

        return ApiResponse<string>.Success("Listing deleted successfully.");
    }

    public async Task<ApiResponse<PropertyListingDto>> GetListingByIdAsync(int listingId)
    {
        var listing = await _context.PropertyListings
            .Include(l => l.Images)
            .Include(l => l.Beds)
            .Include(l => l.Owner)
            .Include(l => l.PropertyCategory)
            .Include(l => l.PropertyType)
            .FirstOrDefaultAsync(l => l.Id == listingId);

        if (listing == null)
            return ApiResponse<PropertyListingDto>.Failure("Listing not found.");

        var dto = _mapper.Map<PropertyListingDto>(listing);
        return ApiResponse<PropertyListingDto>.Success(dto, "Listing retrieved successfully.");
    }

    public async Task<ApiResponse<PaginatedResultDto<PropertyListingDto>>> GetFilteredListingsAsync(PropertySearchFilterDto filter)
    {
        var query = _context.PropertyListings
            .Include(l => l.Images)
            .Include(l => l.Beds)
            .Include(l => l.Owner)
            .Include(l => l.PropertyCategory)
            .Include(l => l.PropertyType)
            .AsQueryable();

        // 1. Enforce active subscription requirement for listing visibility
        var now = DateTime.UtcNow;
        query = query.Where(p => _context.UserSubscriptions.Any(us => 
            us.UserId == p.OwnerId && 
            us.StartDate <= now && 
            us.EndDate >= now));

        // 2. Filter active and unexpired listings
        query = query.Where(p => p.Status == ListingStatus.Active && p.ExpiryDate > now);

        // 3. Category & Type Filters
        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.PropertyCategoryId == filter.CategoryId.Value);

        if (filter.PropertyTypeId.HasValue)
            query = query.Where(p => p.PropertyTypeId == filter.PropertyTypeId.Value);

        if (filter.ListingType.HasValue)
            query = query.Where(p => p.ListingType == filter.ListingType.Value);

        // 4. Location Filters
        if (!string.IsNullOrEmpty(filter.Governorate))
            query = query.Where(p => p.Governorate.Contains(filter.Governorate));

        if (!string.IsNullOrEmpty(filter.City))
            query = query.Where(p => p.City.Contains(filter.City));

        if (!string.IsNullOrEmpty(filter.District))
            query = query.Where(p => p.District.Contains(filter.District));

        // 5. Price Filter
        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        // 6. Amenities Filters
        if (filter.Rooms.HasValue)
            query = query.Where(p => p.Rooms == filter.Rooms.Value);

        if (filter.Bathrooms.HasValue)
            query = query.Where(p => p.Bathrooms == filter.Bathrooms.Value);

        // 7. Student Housing Filter (Property Type ID 5)
        if (filter.PropertyTypeId == 5 || (filter.BedsCount.HasValue || filter.Gender.HasValue || filter.IsAvailable.HasValue || !string.IsNullOrEmpty(filter.NearbyUniversity)))
        {
            query = query.Where(p => p.PropertyTypeId == 5);

            if (filter.Gender.HasValue)
                query = query.Where(p => p.GenderAssignment == filter.Gender.Value);

            if (!string.IsNullOrEmpty(filter.NearbyUniversity))
                query = query.Where(p => p.NearbyUniversity != null && p.NearbyUniversity.Contains(filter.NearbyUniversity));

            if (filter.IsAvailable.HasValue)
            {
                if (filter.IsAvailable.Value)
                    query = query.Where(p => p.Beds.Any(b => b.IsAvailable));
                else
                    query = query.Where(p => p.Beds.All(b => !b.IsAvailable));
            }

            if (filter.BedsCount.HasValue)
                query = query.Where(p => p.Beds.Count == filter.BedsCount.Value);
        }

        // 8. Free Text Search
        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLower();
            query = query.Where(p => 
                p.Title.ToLower().Contains(term) || 
                p.Description.ToLower().Contains(term) || 
                p.Governorate.ToLower().Contains(term) || 
                p.City.ToLower().Contains(term) || 
                p.District.ToLower().Contains(term) || 
                (p.NearbyUniversity != null && p.NearbyUniversity.ToLower().Contains(term)));
        }

        // 9. Sorting
        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "area_desc" => query.OrderByDescending(p => p.Area),
            "date_desc" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt) // Default featured first
        };

        // 10. Pagination
        var count = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var dtos = _mapper.Map<IEnumerable<PropertyListingDto>>(items);
        var result = PaginatedResultDto<PropertyListingDto>.Create(dtos, count, filter.PageNumber, filter.PageSize);
        return ApiResponse<PaginatedResultDto<PropertyListingDto>>.Success(result, "Search results retrieved successfully.");
    }

    public async Task<ApiResponse<IEnumerable<PropertyListingDto>>> GetOwnerListingsAsync(string ownerId)
    {
        var listings = await _context.PropertyListings
            .Include(l => l.Images)
            .Include(l => l.Beds)
            .Include(l => l.PropertyCategory)
            .Include(l => l.PropertyType)
            .Where(l => l.OwnerId == ownerId && l.Status != ListingStatus.Deleted)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        var dtos = _mapper.Map<IEnumerable<PropertyListingDto>>(listings);
        return ApiResponse<IEnumerable<PropertyListingDto>>.Success(dtos, "Owner listings retrieved successfully.");
    }

    public async Task<ApiResponse<string>> PauseListingAsync(int listingId, string ownerId)
    {
        var listing = await _context.PropertyListings.FindAsync(listingId);
        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        listing.Status = ListingStatus.Paused;
        listing.UpdatedAt = DateTime.UtcNow;
        _context.PropertyListings.Update(listing);
        await _context.SaveChangesAsync();

        return ApiResponse<string>.Success("Listing paused successfully.");
    }

    public async Task<ApiResponse<string>> RepublishListingAsync(int listingId, string ownerId)
    {
        var listing = await _context.PropertyListings.FindAsync(listingId);
        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        // Check subscription limits before republishing
        var hasActiveSub = await _subscriptionService.HasActiveSubscriptionAsync(ownerId);
        if (!hasActiveSub)
            return ApiResponse<string>.Failure("An active subscription is required to republish listings.");

        listing.Status = ListingStatus.Active;
        listing.ExpiryDate = DateTime.UtcNow.AddDays(30); // Reset expiry date to 30 days from now
        listing.UpdatedAt = DateTime.UtcNow;
        _context.PropertyListings.Update(listing);
        await _context.SaveChangesAsync();

        return ApiResponse<string>.Success("Listing republished successfully.");
    }

    public async Task<ApiResponse<string>> UploadListingImagesAsync(int listingId, string ownerId, List<IFormFile> images)
    {
        var listing = await _context.PropertyListings.Include(l => l.Images).FirstOrDefaultAsync(l => l.Id == listingId);
        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        if (images == null || images.Count == 0)
            return ApiResponse<string>.Failure("No images selected.");

        if (listing.Images.Count + images.Count > 20)
            return ApiResponse<string>.Failure("A property listing cannot exceed 20 images.");

        foreach (var file in images)
        {
            var imageUrl = await _fileService.UploadFileAsync(file, "properties");
            listing.Images.Add(new PropertyImage
            {
                ImageUrl = imageUrl,
                IsMain = false
            });
        }

        await _context.SaveChangesAsync();
        return ApiResponse<string>.Success("Images uploaded successfully.");
    }

    public async Task<ApiResponse<string>> DeleteListingImageAsync(int listingId, int imageId, string ownerId)
    {
        var listing = await _context.PropertyListings.Include(l => l.Images).FirstOrDefaultAsync(l => l.Id == listingId);
        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        if (listing.Images.Count <= 3)
            return ApiResponse<string>.Failure("A listing must have at least 3 images.");

        var image = listing.Images.FirstOrDefault(i => i.Id == imageId);
        if (image == null)
            return ApiResponse<string>.Failure("Image not found in this listing.");

        // Delete from file storage
        _fileService.DeleteFile(image.ImageUrl);

        _context.PropertyImages.Remove(image);

        // If we deleted the main image, make the first remaining image main
        if (image.IsMain)
        {
            var firstRemaining = listing.Images.FirstOrDefault(i => i.Id != imageId);
            if (firstRemaining != null)
                firstRemaining.IsMain = true;
        }

        await _context.SaveChangesAsync();
        return ApiResponse<string>.Success("Image deleted successfully.");
    }

    public async Task<ApiResponse<string>> SetMainImageAsync(int listingId, int imageId, string ownerId)
    {
        var listing = await _context.PropertyListings.Include(l => l.Images).FirstOrDefaultAsync(l => l.Id == listingId);
        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        var image = listing.Images.FirstOrDefault(i => i.Id == imageId);
        if (image == null)
            return ApiResponse<string>.Failure("Image not found in this listing.");

        foreach (var img in listing.Images)
        {
            img.IsMain = img.Id == imageId;
        }

        await _context.SaveChangesAsync();
        return ApiResponse<string>.Success("Main image updated successfully.");
    }

    public async Task<ApiResponse<IEnumerable<PropertyCategoryDto>>> GetCategoriesAsync()
    {
        var categories = await _context.PropertyCategories.ToListAsync();
        var dtos = _mapper.Map<IEnumerable<PropertyCategoryDto>>(categories);
        return ApiResponse<IEnumerable<PropertyCategoryDto>>.Success(dtos, "Categories retrieved successfully.");
    }

    public async Task<ApiResponse<IEnumerable<PropertyTypeDto>>> GetTypesAsync()
    {
        var types = await _context.PropertyTypes.ToListAsync();
        var dtos = _mapper.Map<IEnumerable<PropertyTypeDto>>(types);
        return ApiResponse<IEnumerable<PropertyTypeDto>>.Success(dtos, "Property types retrieved successfully.");
    }

    public async Task<ApiResponse<string>> ChangeBedAvailabilityAsync(int listingId, int bedId, bool isAvailable, string ownerId)
    {
        var listing = await _context.PropertyListings.FindAsync(listingId);
        if (listing == null)
            return ApiResponse<string>.Failure("Listing not found.");

        if (listing.OwnerId != ownerId)
            return ApiResponse<string>.Failure("Unauthorized.");

        var bed = await _context.StudentHousingBeds.FirstOrDefaultAsync(b => b.Id == bedId && b.PropertyListingId == listingId);
        if (bed == null)
            return ApiResponse<string>.Failure("Bed not found.");

        bed.IsAvailable = isAvailable;
        bed.UpdatedAt = DateTime.UtcNow;

        _context.StudentHousingBeds.Update(bed);
        await _context.SaveChangesAsync();

        return ApiResponse<string>.Success($"Bed availability updated to {isAvailable}.", "Bed availability updated.");
    }
}
