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
    public class ProblemConfiguration : IEntityTypeConfiguration<Problem>
    {
        public void Configure(EntityTypeBuilder<Problem> builder)
        {
            builder.ToTable("Problems");
            builder.HasKey(x => x.ProblemId);

            builder.Property(x => x.ProblemTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ProblemDescription).IsRequired();
            builder.Property(x => x.ProblemIcon).IsRequired(false);
            builder.Property(x => x.ProblemCreatedAt).IsRequired();
        }
    }

}
