using Nestora.Domain.Enums;

namespace Nestora.Application.DTOs.Property;

public class PropertySearchFilterDto
{
    public int? CategoryId { get; set; }
    public int? PropertyTypeId { get; set; }
    public ListingType? ListingType { get; set; }
    
    public string? Governorate { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    
    public int? Rooms { get; set; }
    public int? Bathrooms { get; set; }
    
    // Student housing search options
    public int? BedsCount { get; set; }
    public GenderAssignment? Gender { get; set; }
    public bool? IsAvailable { get; set; }
    public string? NearbyUniversity { get; set; }
    
    public string? SearchTerm { get; set; }
    
    public string? SortBy { get; set; } // "price_asc", "price_desc", "date_desc", "area_desc"
    
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
