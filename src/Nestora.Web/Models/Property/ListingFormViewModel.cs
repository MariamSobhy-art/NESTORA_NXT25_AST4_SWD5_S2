using Nestora.Application.DTOs.Property;

namespace Nestora.Web.Models.Property;

public class ListingFormViewModel
{
    public CreateListingDto CreateDto { get; set; } = new();
    public UpdateListingDto UpdateDto { get; set; } = new();
    public IEnumerable<PropertyCategoryDto> Categories { get; set; } = new List<PropertyCategoryDto>();
    public IEnumerable<PropertyTypeDto> Types { get; set; } = new List<PropertyTypeDto>();
    
    public bool IsEdit { get; set; }
    public int ListingId { get; set; }
    
    // For displaying existing images in edit mode
    public List<PropertyImageDto> ExistingImages { get; set; } = new();
}
