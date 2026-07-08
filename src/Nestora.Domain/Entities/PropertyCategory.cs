using Nestora.Domain.Common;

namespace Nestora.Domain.Entities;

public class PropertyCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty; // e.g. Residential, Commercial
    public ICollection<PropertyListing> PropertyListings { get; set; } = new List<PropertyListing>();
}
