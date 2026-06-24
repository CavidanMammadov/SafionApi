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
    public class SectorConfiguration : IEntityTypeConfiguration<Sector>
    {
        public void Configure(EntityTypeBuilder<Sector> builder)
        {
            builder.ToTable("Sectors");
            builder.HasKey(x => x.SectorId);

            builder.Property(x => x.SectorType).IsRequired();
            builder.Property(x => x.SectorDescription).IsRequired();
            builder.Property(x => x.SectorCreatedAt).IsRequired();
        }
    }

}
