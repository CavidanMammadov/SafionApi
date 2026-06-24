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
    public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.ToTable("Resources");
            builder.HasKey(x => x.ResourceId);

            builder.Property(x => x.ResourceCategory).IsRequired().HasMaxLength(100);
            builder.Property(x => x.ResourceLegalActName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ResourceUrl).IsRequired();
            builder.Property(x => x.ResourceCreatedAt).IsRequired();
        }
    }

}
