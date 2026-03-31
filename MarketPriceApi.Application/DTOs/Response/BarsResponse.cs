using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.DTOs.Response;

public class BarsResponse
{
    public List<BarDto> Data { get; set; } = new();
}

public class BarDto
{
    public DateTime T { get; set; }
    public decimal O { get; set; }
    public decimal H { get; set; }
    public decimal L { get; set; }
    public decimal C { get; set; }
    public int V { get; set; }
}