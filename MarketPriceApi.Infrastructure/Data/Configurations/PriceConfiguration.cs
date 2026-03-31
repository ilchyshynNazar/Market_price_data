using MarketPriceApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Data.Configurations;

public class PriceConfiguration : IEntityTypeConfiguration<Price>
{
    public void Configure(EntityTypeBuilder<Price> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Last)
               .IsRequired()
               .HasColumnType("decimal(18,6)");

        builder.Property(x => x.Bid)
               .IsRequired()
               .HasColumnType("decimal(18,6)");

        builder.Property(x => x.Ask)
               .IsRequired()
               .HasColumnType("decimal(18,6)");

        builder.Property(x => x.Timestamp)
               .IsRequired();

        builder.HasIndex(x => x.InstrumentId);
    }
}
