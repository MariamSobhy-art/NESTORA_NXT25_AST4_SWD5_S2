using Nestora.Domain.Common;

namespace Nestora.Domain.Entities;

public class StudentHousingBed : BaseEntity
{
    public int PropertyListingId { get; set; }
    public PropertyListing PropertyListing { get; set; } = null!;
    public string BedNumber { get; set; } = string.Empty;
    public decimal BedPrice { get; set; }
    public bool IsAvailable { get; set; } = true;
}
