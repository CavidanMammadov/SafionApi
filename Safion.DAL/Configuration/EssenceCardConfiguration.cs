using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.DAL.Configuration
{
    public class EssenceCardConfiguration : IEntityTypeConfiguration<EssenceCard>
    {
        public void Configure(EntityTypeBuilder<EssenceCard> builder)
        {
            builder.ToTable("EssenceCards");
            builder.HasKey(x => x.EssenceCardId);

            builder.Property(x => x.EssenceCardSector).IsRequired();
            builder.Property(x => x.EssenceCardTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.EssenceCardDescription).IsRequired();
            builder.Property(x => x.EssenceCardIcon).IsRequired();
            builder.Property(x => x.EssenceCardCreatedAt).IsRequired();
        }
    }

}
