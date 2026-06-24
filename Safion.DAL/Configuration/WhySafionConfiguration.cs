using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class WhySafionConfiguration : IEntityTypeConfiguration<WhySafion>
    {
        public void Configure(EntityTypeBuilder<WhySafion> builder)
        {
            builder.ToTable("WhySafions");
            builder.HasKey(x => x.WhySafionId);

            builder.Property(x => x.WhySafionTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.WhySafionDesc).IsRequired();
            builder.Property(x => x.WhySafionIcon).IsRequired(false);
            builder.Property(x => x.WhySafionCreatedAt).IsRequired();
        }
    }

}
