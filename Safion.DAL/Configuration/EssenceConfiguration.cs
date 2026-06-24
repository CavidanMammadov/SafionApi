using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class EssenceConfiguration : IEntityTypeConfiguration<Essence>
    {
        public void Configure(EntityTypeBuilder<Essence> builder)
        {
            builder.ToTable("Essences");
            builder.HasKey(x => x.EssenceId);

            builder.Property(x => x.EssenceSector).IsRequired();
            builder.Property(x => x.EssenceTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.EssenceDescription).IsRequired();
            builder.Property(x => x.EssenceIcon).IsRequired();
            builder.Property(x => x.EssenceCreatedAt).IsRequired();
        }
    }

}
