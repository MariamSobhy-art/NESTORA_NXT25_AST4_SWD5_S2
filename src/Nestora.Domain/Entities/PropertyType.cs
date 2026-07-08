using Nestora.Domain.Common;

namespace Nestora.Domain.Entities;

public class PropertyType : BaseEntity
{
    public string Name { get; set; } = string.Empty; // e.g. Furnished Apartment, Unfurnished Apartment, Office, Shop, Student Housing
    public ICollection<PropertyListing> PropertyListings { get; set; } = new List<PropertyListing>();
}
