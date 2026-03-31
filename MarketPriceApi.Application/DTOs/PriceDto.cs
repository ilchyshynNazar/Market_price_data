using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.DTOs;

public class PriceDto
{
    public string Symbol { get; set; }
    public decimal? Last { get; set; }
    public DateTime Timestamp { get; set; }
}
