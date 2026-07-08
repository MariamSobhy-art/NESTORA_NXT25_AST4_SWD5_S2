using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nestora.Domain.Entities;

namespace Nestora.Infrastructure.Data.Configurations;

public class PropertyCategoryConfiguration : IEntityTypeConfiguration<PropertyCategory>
{
    public void Configure(EntityTypeBuilder<PropertyCategory> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasMany(c => c.PropertyListings)
            .WithOne(p => p.PropertyCategory)
            .HasForeignKey(p => p.PropertyCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed initial data
        builder.HasData(
            new PropertyCategory { Id = 1, Name = "Residential", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new PropertyCategory { Id = 2, Name = "Commercial", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
