using MarketPriceApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Abstraction;

public interface IInstrumentService
{
    Task SyncInstrumentsAsync();
    Task<List<Instrument>> GetAllAsync();
}
