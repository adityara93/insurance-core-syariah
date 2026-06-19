using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TSolution.Domain.Entities;

namespace TSolution.Infrastructure.Persistence.Configurations;

public class PolicyConfig : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.ToTable("trx_policy");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PolicyNo)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.ContributionAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .HasConversion<int>();
    }
}