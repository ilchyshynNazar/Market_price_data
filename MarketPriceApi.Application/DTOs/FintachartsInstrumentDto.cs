using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.DTOs;

public class FintachartsInstrumentDto
{
    public string Id { get; set; } 
    public string Symbol { get; set; } 
    public string Name { get; set; } = "Unknown";
    public string Provider { get; set; }
    public string Kind { get; set; } 
}
