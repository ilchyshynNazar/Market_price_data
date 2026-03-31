using MarketPriceApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Data.Configurations;

public class InstrumentConfiguration : IEntityTypeConfiguration<Instrument>
{
    public void Configure(EntityTypeBuilder<Instrument> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ExternalId)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Symbol)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(x => x.Provider)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.Kind)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.Name)
               .HasMaxLength(100);

        builder.HasMany(x => x.Prices)
               .WithOne(p => p.Instrument)
               .HasForeignKey(p => p.InstrumentId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
