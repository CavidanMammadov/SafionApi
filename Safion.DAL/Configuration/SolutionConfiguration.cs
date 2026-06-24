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
    public class SolutionConfiguration : IEntityTypeConfiguration<Solution>
    {
        public void Configure(EntityTypeBuilder<Solution> builder)
        {
            builder.ToTable("Solutions");
            builder.HasKey(x => x.SolutionId);

            builder.Property(x => x.SolutionSector).IsRequired();
            builder.Property(x => x.SolutionTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.SolutionDescription).IsRequired();
            builder.Property(x => x.SolutionIcon).IsRequired().HasMaxLength(100);
            builder.Property(x => x.SolutionCreatedAt).IsRequired();
        }
    }

}
