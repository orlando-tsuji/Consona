using Consona.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Consona.Infrastructure.Persistence.Configurations
{
    public sealed class NaipeConfiguration : IEntityTypeConfiguration<Naipe>
    {
        public void Configure(EntityTypeBuilder<Naipe> builder)
        {
            builder.ToTable("Naipes");
            
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();

            builder.HasIndex(x => x.Name).IsUnique();
        }
    }
}