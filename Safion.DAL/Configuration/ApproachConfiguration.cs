using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class ApproachConfiguration : IEntityTypeConfiguration<Approach>
    {
        public void Configure(EntityTypeBuilder<Approach> builder)
        {
            builder.ToTable("Approaches");
            builder.HasKey(x => x.ApproachId);

            builder.Property(x => x.ApproachTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ApproachDescription).IsRequired();
            builder.Property(x => x.ApproachIcon).IsRequired().HasMaxLength(100);
            builder.Property(x => x.ApproachCreatedAt).IsRequired();
        }
    }

}
