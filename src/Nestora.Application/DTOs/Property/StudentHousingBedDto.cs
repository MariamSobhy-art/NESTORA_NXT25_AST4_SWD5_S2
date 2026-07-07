namespace Nestora.Application.DTOs.Property;

public class StudentHousingBedDto
{
    public int Id { get; set; }
    public string BedNumber { get; set; } = string.Empty;
    public decimal BedPrice { get; set; }
    public bool IsAvailable { get; set; }
}
