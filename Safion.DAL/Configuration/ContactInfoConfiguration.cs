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
    public class ContactInfoConfiguration : IEntityTypeConfiguration<ContactInfo>
    {
        public void Configure(EntityTypeBuilder<ContactInfo> builder)
        {
            builder.ToTable("ContactInfos");
            builder.HasKey(x => x.ContactInfoId);

            builder.Property(x => x.ContactInfoEmail).IsRequired().HasMaxLength(150);
            builder.Property(x => x.ContactInfoPhone).IsRequired().HasMaxLength(30);
            builder.Property(x => x.ContactInfoAddress).IsRequired().HasMaxLength(300);
            builder.Property(x => x.ContactInfoCreatedAt).IsRequired();

            builder.HasMany(x => x.SocialMedias)
                .WithOne(x => x.ContactInfo)
                .HasForeignKey(x => x.SocialMediaContactInfoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
