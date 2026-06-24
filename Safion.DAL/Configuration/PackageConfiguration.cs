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
    public class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> builder)
        {
            builder.ToTable("Packages");
            builder.HasKey(x => x.PackageId);

            builder.Property(x => x.PackageCreatedAt).IsRequired();

            builder.HasMany(x => x.Options)
                .WithOne(x => x.Package)
                .HasForeignKey(x => x.PackageOptionPackageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }


}
