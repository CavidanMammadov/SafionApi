using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Entities;

namespace Safion.DAL.Configuration
{
    public class ProgramPurposeConfiguration : IEntityTypeConfiguration<ProgramPurpose>
    {
        public void Configure(EntityTypeBuilder<ProgramPurpose> builder)
        {
            builder.ToTable("ProgramPurposes");
            builder.HasKey(x => x.ProgramPurposeId);

            builder.Property(x => x.ProgramPurposePurpose).IsRequired();
            builder.Property(x => x.ProgramPurposeCreatedAt).IsRequired();
        }
    }

}
