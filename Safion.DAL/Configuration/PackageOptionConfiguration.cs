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
    public class PackageOptionConfiguration : IEntityTypeConfiguration<PackageOption>
    {
        public void Configure(EntityTypeBuilder<PackageOption> builder)
        {
            builder.ToTable("PackageOptions");
            builder.HasKey(x => x.PackageOptionId);

            builder.Property(x => x.PackageOptionSectionId).IsRequired();
            builder.Property(x => x.PackageOptionDataString).IsRequired().HasMaxLength(200);
            builder.Property(x => x.PackageOptionCreatedAt).IsRequired();
        }
    }

}