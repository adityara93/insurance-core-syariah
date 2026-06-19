using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TSolution.Domain.Entities;

namespace TSolution.Infrastructure.Persistence.Configurations;

public class ProductConfig : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("mst_product");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ProductName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ContributionAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CoverageAmount)
            .HasPrecision(18, 2);
    }
}