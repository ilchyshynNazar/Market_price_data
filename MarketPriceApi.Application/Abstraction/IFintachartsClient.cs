using MarketPriceApi.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Abstraction;

public interface IFintachartsClient
{
    Task<List<FintachartsInstrumentDto>> GetInstrumentsAsync(
        string? symbol = null,
        int? page = null,
        int? size = null);

    Task<decimal?> GetLastPriceAsync(string externalInstrumentId);
}
