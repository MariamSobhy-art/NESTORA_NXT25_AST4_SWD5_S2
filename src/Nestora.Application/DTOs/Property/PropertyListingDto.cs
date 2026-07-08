using Nestora.Domain.Enums;

namespace Nestora.Application.DTOs.Property;

public class PropertyListingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public ListingType ListingType { get; set; }
    public decimal Price { get; set; }
    
    public string Governorate { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string FullAddress { get; set; } = string.Empty;
    
    public double Area { get; set; }
    public int Floor { get; set; }
    public int TotalFloors { get; set; }
    public int Rooms { get; set; }
    public int Bathrooms { get; set; }
    public int YearBuilt { get; set; }
    
    public ListingStatus Status { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsFeatured { get; set; }
    
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerPhoneNumber { get; set; } = string.Empty;
    public string? OwnerProfileImageUrl { get; set; }
    
    public int PropertyCategoryId { get; set; }
    public string PropertyCategoryName { get; set; } = string.Empty;
    
    public int PropertyTypeId { get; set; }
    public string PropertyTypeName { get; set; } = string.Empty;
    
    // Student Housing Specific
    public GenderAssignment? GenderAssignment { get; set; }
    public SharingType? SharingType { get; set; }
    public string? NearbyUniversity { get; set; }
    public string? Utilities { get; set; }
    
    public List<PropertyImageDto> Images { get; set; } = new();
    public List<StudentHousingBedDto> Beds { get; set; } = new();
}
