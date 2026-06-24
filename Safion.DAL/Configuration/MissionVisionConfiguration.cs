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
    public class MissionVisionConfiguration : IEntityTypeConfiguration<MissionVision>
    {
        public void Configure(EntityTypeBuilder<MissionVision> builder)
        {
            builder.ToTable("MissionVisions");
            builder.HasKey(x => x.MissionVisionId);

            builder.Property(x => x.MissionVisionTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.MissionVisionDescription).IsRequired();
            builder.Property(x => x.MissionVisionIcon).IsRequired(false);
            builder.Property(x => x.MissionVisionCreatedAt).IsRequired();
        }
    }

}
