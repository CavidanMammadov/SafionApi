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
    public class DifficultyConfiguration : IEntityTypeConfiguration<Difficulty>
    {
        public void Configure(EntityTypeBuilder<Difficulty> builder)
        {
            builder.ToTable("Difficulties");
            builder.HasKey(x => x.DifficultyId);

            builder.Property(x => x.DifficultySector).IsRequired();
            builder.Property(x => x.DifficultyTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.DifficultyDescription).IsRequired();
            builder.Property(x => x.DifficultyIcon).IsRequired().HasMaxLength(100);
            builder.Property(x => x.DifficultyCreatedAt).IsRequired();
        }
    }
}
