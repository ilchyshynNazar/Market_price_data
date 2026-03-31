using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Infrastructure.Background.Dtos;

public class PriceUpdateResponse
{
    public string Type { get; set; }
    public List<QuoteDto> Quotes { get; set; } 
}

public class QuoteDto
{
    public string InstrumentId { get; set; }
    public decimal Last { get; set; } 
    public decimal Bid { get; set; }  
    public decimal Ask { get; set; }  
}
