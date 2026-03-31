using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Domain.Entities;

public class Price
{
    public Guid Id { get; set; }

    public Guid InstrumentId { get; set; }
    public Instrument Instrument { get; set; }

    public decimal Last { get; set; }
    public decimal Bid { get; set; }
    public decimal Ask { get; set; }

    public DateTime Timestamp { get; set; }
}

