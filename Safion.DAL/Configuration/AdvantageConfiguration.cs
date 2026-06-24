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
    public class AdvantageConfiguration : IEntityTypeConfiguration<Advantage>
    {
        public void Configure(EntityTypeBuilder<Advantage> builder)
        {
            builder.ToTable("Advantages");
            builder.HasKey(x => x.AdvantageId);

            builder.Property(x => x.AdvantageTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.AdvantageDescription).IsRequired();
            builder.Property(x => x.AdvantageCreatedAt).IsRequired();
        }
    }

}
