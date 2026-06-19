using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TSolution.Domain.Entities;

namespace TSolution.Infrastructure.Persistence.Configurations;

public class ClaimConfig : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.ToTable("trx_claim");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClaimNo)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.ClaimAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .HasConversion<int>();
    }
}