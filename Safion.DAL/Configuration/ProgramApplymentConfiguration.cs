using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Safion.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.DAL.Configuration
{
    public class ProgramApplymentConfiguration : IEntityTypeConfiguration<ProgramApplyment>
    {
        public void Configure(EntityTypeBuilder<ProgramApplyment> builder)
        {
            builder.ToTable("ProgramApplyments");
            builder.HasKey(x => x.ProgramApplymentId);

            builder.Property(x => x.ProgramApplymentApplyment).IsRequired();
            builder.Property(x => x.ProgramApplymentCreatedAt).IsRequired();
        }
    }

}
