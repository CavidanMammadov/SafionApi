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
    public class RiskFactorConfiguration : IEntityTypeConfiguration<RiskFactor>
    {
        public void Configure(EntityTypeBuilder<RiskFactor> builder)
        {
            builder.ToTable("RiskFactors");
            builder.HasKey(x => x.RiskFactorId);

            builder.Property(x => x.RiskFactorFactors).IsRequired();
            builder.Property(x => x.RiskFactorCreatedAt).IsRequired();
        }
    }

}
