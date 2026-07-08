using Nestora.Application.Common;
using Nestora.Application.DTOs.Property;

namespace Nestora.Web.Models.Property;

public class SearchListingsViewModel
{
    public PropertySearchFilterDto Filter { get; set; } = new();
    public PaginatedResultDto<PropertyListingDto> Result { get; set; } = new();
    public IEnumerable<PropertyCategoryDto> Categories { get; set; } = new List<PropertyCategoryDto>();
    public IEnumerable<PropertyTypeDto> Types { get; set; } = new List<PropertyTypeDto>();
}
