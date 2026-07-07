using Nestora.Domain.Enums;

namespace Nestora.Application.DTOs.Property;

public class CreateListingDto
{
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
    
    public int PropertyCategoryId { get; set; }
    public int PropertyTypeId { get; set; }
    
    // Student Housing Specific (Optional)
    public GenderAssignment? GenderAssignment { get; set; }
    public SharingType? SharingType { get; set; }
    public string? NearbyUniversity { get; set; }
    public string? Utilities { get; set; }
    
    public List<CreateStudentHousingBedDto> Beds { get; set; } = new();
}
