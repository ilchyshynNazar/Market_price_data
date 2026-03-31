using MarketPriceApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Abstraction;

public interface IInstrumentRepository
{
    Task<List<Instrument>> GetAllAsync();
    Task<bool> ExistsByExternalIdAsync(string externalId);
    Task AddAsync(Instrument instrument);
}
