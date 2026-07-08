using Nestora.Domain.Common;

namespace Nestora.Domain.Entities;

public class PropertyImage : BaseEntity
{
    public int PropertyListingId { get; set; }
    public PropertyListing PropertyListing { get; set; } = null!;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsMain { get; set; }
}
