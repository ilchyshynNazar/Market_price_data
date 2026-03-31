using MarketPriceApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Abstraction;

public interface IPriceRepository
{
    Task<Price?> GetByInstrumentIdAsync(Guid instrumentId);
    Task AddAsync(Price price);
    Task UpdateAsync(Price price);
    Task<List<Price>> GetBySymbolsAsync(List<string> symbols);
}
