using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nestora.Domain.Entities;

namespace Nestora.Infrastructure.Data.Configurations;

public class PropertyListingConfiguration : IEntityTypeConfiguration<PropertyListing>
{
    public void Configure(EntityTypeBuilder<PropertyListing> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.Governorate)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.District)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.FullAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.NearbyUniversity)
            .HasMaxLength(200);

        builder.Property(p => p.Utilities)
            .HasMaxLength(500);

        // Relationships
        builder.HasOne(p => p.Owner)
            .WithMany()
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.PropertyCategory)
            .WithMany(c => c.PropertyListings)
            .HasForeignKey(p => p.PropertyCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.PropertyType)
            .WithMany(t => t.PropertyListings)
            .HasForeignKey(p => p.PropertyTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Images)
            .WithOne(i => i.PropertyListing)
            .HasForeignKey(i => i.PropertyListingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Beds)
            .WithOne(b => b.PropertyListing)
            .HasForeignKey(b => b.PropertyListingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
