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
    public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
    {
        public void Configure(EntityTypeBuilder<Application> builder)
        {
            builder.ToTable("Applications");
            builder.HasKey(x => x.ApplicationId);

            builder.Property(x => x.ApplicationFullName).IsRequired().HasMaxLength(150);
            builder.Property(x => x.ApplicationPosition).IsRequired().HasMaxLength(150);
            builder.Property(x => x.ApplicationCompanyName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ApplicationEmail).IsRequired().HasMaxLength(150);
            builder.Property(x => x.ApplicationPhone).IsRequired().HasMaxLength(20);
            builder.Property(x => x.ApplicationSector).IsRequired().HasMaxLength(100);
            builder.Property(x => x.ApplicationEmployeeCount).IsRequired(false).HasMaxLength(50);
            builder.Property(x => x.ApplicationFacilityCount).IsRequired(false);
            builder.Property(x => x.ApplicationRequestedFacilityCount).IsRequired(false);
            builder.Property(x => x.ApplicationDescription).IsRequired();
            builder.Property(x => x.ApplicationFilePath).IsRequired(false);
            builder.Property(x => x.ApplicationStartDate).IsRequired();
            builder.Property(x => x.ApplicationCreatedAt).IsRequired();

            builder.HasMany(x => x.InterestedServices)
                .WithOne(x => x.Application)
                .HasForeignKey(x => x.ApplicationInterestedServiceApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
