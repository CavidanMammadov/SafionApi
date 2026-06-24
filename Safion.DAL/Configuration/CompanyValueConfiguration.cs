using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class CompanyValueConfiguration : IEntityTypeConfiguration<CompanyValue>
    {
        public void Configure(EntityTypeBuilder<CompanyValue> builder)
        {
            builder.ToTable("CompanyValues");
            builder.HasKey(x => x.CompanyValueId);

            builder.Property(x => x.CompanyValueTitle).IsRequired().HasMaxLength(200);
            builder.Property(x => x.CompanyValueDescription).IsRequired();
            builder.Property(x => x.CompanyValueIcon).IsRequired().HasMaxLength(100);
            builder.Property(x => x.CompanyValueCreatedAt).IsRequired();
        }
    }
}
