using MarketPriceApi.Application.DTOs;
using MarketPriceApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Abstraction;

public interface IPriceService
{
    Task UpdatePriceAsync(
         string externalInstrumentId,
         decimal? last,
         decimal? bid,
         decimal? ask,
         DateTime timestamp);

    Task<List<PriceDto>> GetPricesAsync(List<string> symbols);

    Task InitializePricesAsync(IFintachartsClient fintachartsClient);
}
