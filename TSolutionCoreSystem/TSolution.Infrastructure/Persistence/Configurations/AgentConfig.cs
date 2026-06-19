using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TSolution.Domain.Entities;

namespace Insurance.Infrastructure.Persistence.Configurations;

public class AgentConfig : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("mst_agent");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AgentCode)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.AgentName)
            .HasMaxLength(150)
            .IsRequired();
    }
}