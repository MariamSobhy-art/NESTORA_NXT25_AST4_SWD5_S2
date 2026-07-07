using Microsoft.AspNetCore.Http;
using Nestora.Application.Common;
using Nestora.Application.DTOs.Property;

namespace Nestora.Application.Interfaces;

public interface IPropertyService
{
    Task<ApiResponse<PropertyListingDto>> CreateListingAsync(string ownerId, CreateListingDto dto, List<IFormFile> images);
    Task<ApiResponse<PropertyListingDto>> UpdateListingAsync(int listingId, string ownerId, UpdateListingDto dto);
    Task<ApiResponse<string>> DeleteListingAsync(int listingId, string ownerId);
    Task<ApiResponse<PropertyListingDto>> GetListingByIdAsync(int listingId);
    Task<ApiResponse<PaginatedResultDto<PropertyListingDto>>> GetFilteredListingsAsync(PropertySearchFilterDto filter);
    Task<ApiResponse<IEnumerable<PropertyListingDto>>> GetOwnerListingsAsync(string ownerId);
    
    Task<ApiResponse<string>> PauseListingAsync(int listingId, string ownerId);
    Task<ApiResponse<string>> RepublishListingAsync(int listingId, string ownerId);
    
    Task<ApiResponse<string>> UploadListingImagesAsync(int listingId, string ownerId, List<IFormFile> images);
    Task<ApiResponse<string>> DeleteListingImageAsync(int listingId, int imageId, string ownerId);
    Task<ApiResponse<string>> SetMainImageAsync(int listingId, int imageId, string ownerId);
    
    Task<ApiResponse<IEnumerable<PropertyCategoryDto>>> GetCategoriesAsync();
    Task<ApiResponse<IEnumerable<PropertyTypeDto>>> GetTypesAsync();
    
    Task<ApiResponse<string>> ChangeBedAvailabilityAsync(int listingId, int bedId, bool isAvailable, string ownerId);
}
