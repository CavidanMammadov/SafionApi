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
    public class ConditionConfiguration : IEntityTypeConfiguration<Condition>
    {
        public void Configure(EntityTypeBuilder<Condition> builder)
        {
            builder.ToTable("Conditions");
            builder.HasKey(x => x.ConditionId);

            builder.Property(x => x.ConditionDuration).IsRequired().HasMaxLength(50);
            builder.Property(x => x.ConditionWorkingHours).IsRequired().HasMaxLength(50);
            builder.Property(x => x.ConditionWorkingDays).IsRequired().HasMaxLength(50);
            builder.Property(x => x.ConditionEmail).IsRequired().HasMaxLength(150);
            builder.Property(x => x.ConditionCreatedAt).IsRequired();
        }
    }

}
