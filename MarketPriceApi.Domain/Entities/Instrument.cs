using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Domain.Entities;

public class Instrument
{
    public Guid Id { get; set; }
    public string Symbol { get; set; }
    public string Name { get; set; }
    public string Provider { get; set; }
    public string Kind { get; set; }    
    public string ExternalId { get; set; }  

    public ICollection<Price> Prices { get; set; }  
}
