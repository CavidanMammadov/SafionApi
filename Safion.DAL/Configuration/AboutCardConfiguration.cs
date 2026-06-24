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
    public class AboutCardConfiguration : IEntityTypeConfiguration<AboutCard>
    {
        public void Configure(EntityTypeBuilder<AboutCard> builder)
        {
            builder.ToTable("AboutCards");
            builder.HasKey(x => x.AboutCardId);

            builder.Property(x => x.AboutCardDescription).IsRequired();
            builder.Property(x => x.AboutCardCreatedAt).IsRequired();
        }
    }

}
