using Nestora.Domain.Common;
using Nestora.Domain.Enums;

namespace Nestora.Domain.Entities;

public class PropertyListing : BaseEntity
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
    
    public ListingStatus Status { get; set; } = ListingStatus.Active;
    public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.AddDays(30);
    public bool IsFeatured { get; set; }
    
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser Owner { get; set; } = null!;
    
    public int PropertyCategoryId { get; set; }
    public PropertyCategory PropertyCategory { get; set; } = null!;
    
    public int PropertyTypeId { get; set; }
    public PropertyType PropertyType { get; set; } = null!;
    
    // Student Housing Specific
    public GenderAssignment? GenderAssignment { get; set; }
    public SharingType? SharingType { get; set; }
    public string? NearbyUniversity { get; set; }
    public string? Utilities { get; set; } // Description of utilities or configuration
    
    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
    public ICollection<StudentHousingBed> Beds { get; set; } = new List<StudentHousingBed>();
}
