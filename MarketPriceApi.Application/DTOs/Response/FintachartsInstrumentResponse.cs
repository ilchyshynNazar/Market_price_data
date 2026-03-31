using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.DTOs.Response;

public class FintachartsInstrumentResponse
{
    public List<FintachartsInstrumentDto> Data { get; set; }
}
