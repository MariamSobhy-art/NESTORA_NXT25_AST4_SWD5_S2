using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nestora.Domain.Entities;
using Nestora.Domain.Enums;

namespace Nestora.Infrastructure.Data.Configurations;

public class SubscriptionPackageConfiguration : IEntityTypeConfiguration<SubscriptionPackage>
{
    public void Configure(EntityTypeBuilder<SubscriptionPackage> builder)
    {
        builder.HasKey(sp => sp.Id);

        builder.Property(sp => sp.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(sp => sp.Description)
            .HasMaxLength(500);

        builder.Property(sp => sp.Price)
            .HasPrecision(18, 2);

        // Seed packages
        builder.HasData(
            new SubscriptionPackage
            {
                Id = 1,
                Name = "Basic",
                Description = "Perfect for individual owners starting out. Includes 5 listings.",
                Tier = SubscriptionTier.Basic,
                Price = 100.00m,
                MaxListings = 5,
                FeaturedListings = 0,
                DurationInDays = 30,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new SubscriptionPackage
            {
                Id = 2,
                Name = "Standard",
                Description = "Great for active owners. Includes 20 listings and 5 featured listings.",
                Tier = SubscriptionTier.Standard,
                Price = 250.00m,
                MaxListings = 20,
                FeaturedListings = 5,
                DurationInDays = 30,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new SubscriptionPackage
            {
                Id = 3,
                Name = "Premium",
                Description = "For agencies and large scale owners. Includes 100 listings and 25 featured listings.",
                Tier = SubscriptionTier.Premium,
                Price = 500.00m,
                MaxListings = 100,
                FeaturedListings = 25,
                DurationInDays = 30,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
