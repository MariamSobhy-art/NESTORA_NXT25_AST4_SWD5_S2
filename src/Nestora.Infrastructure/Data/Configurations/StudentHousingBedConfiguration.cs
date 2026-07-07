using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nestora.Domain.Entities;

namespace Nestora.Infrastructure.Data.Configurations;

public class StudentHousingBedConfiguration : IEntityTypeConfiguration<StudentHousingBed>
{
    public void Configure(EntityTypeBuilder<StudentHousingBed> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.BedNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.BedPrice)
            .HasPrecision(18, 2);
    }
}
