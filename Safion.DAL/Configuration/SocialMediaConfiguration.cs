using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class SocialMediaConfiguration : IEntityTypeConfiguration<SocialMedia>
    {
        public void Configure(EntityTypeBuilder<SocialMedia> builder)
        {
            builder.ToTable("SocialMedias");
            builder.HasKey(x => x.SocialMediaId);

            builder.Property(x => x.SocialMediaPlatform).IsRequired();
            builder.Property(x => x.SocialMediaUrl).IsRequired().HasMaxLength(300);
            builder.Property(x => x.SocialMediaCreatedAt).IsRequired();
        }
    }

}
