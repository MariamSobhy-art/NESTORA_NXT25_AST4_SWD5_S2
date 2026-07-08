namespace Nestora.Application.DTOs.Property;

public class PropertyImageDto
{
    public int Id { get; set; }
    public int PropertyListingId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsMain { get; set; }
}
