using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class LandingConfiguration : IEntityTypeConfiguration<Landing>
    {
        public void Configure(EntityTypeBuilder<Landing> builder)
        {
            builder.ToTable("Landings");
            builder.HasKey(x => x.LandingId);

            builder.Property(x => x.LandingTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.LandingHighlight).IsRequired().HasMaxLength(200);
            builder.Property(x => x.LandingDescription).IsRequired();
            builder.Property(x => x.LandingImage).IsRequired(false);
            builder.Property(x => x.LandingCreatedAt).IsRequired();
        }
    }

}
