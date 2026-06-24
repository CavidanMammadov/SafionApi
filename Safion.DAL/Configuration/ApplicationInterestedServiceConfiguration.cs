using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.DAL.Configuration
{
    public class ApplicationInterestedServiceConfiguration : IEntityTypeConfiguration<ApplicationInterestedService>
    {
        public void Configure(EntityTypeBuilder<ApplicationInterestedService> builder)
        {
            builder.ToTable("ApplicationInterestedServices");
            builder.HasKey(x => x.ApplicationInterestedServiceId);

            builder.Property(x => x.ApplicationInterestedServiceServiceName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.ApplicationInterestedServiceCreatedAt).IsRequired();

        }
    }
}
