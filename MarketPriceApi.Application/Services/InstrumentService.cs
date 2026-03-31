using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Services;

public class InstrumentService : IInstrumentService
{
    private readonly IInstrumentRepository _repo;
    private readonly IFintachartsClient _client;

    public InstrumentService(IInstrumentRepository repo, IFintachartsClient client)
    {
        _repo = repo;
        _client = client;
    }

    public async Task SyncInstrumentsAsync()
    {
        var external = await _client.GetInstrumentsAsync();

        foreach (var ext in external)
        {
            if (!await _repo.ExistsByExternalIdAsync(ext.Id))
            {
                await _repo.AddAsync(new Instrument
                {
                    Id = Guid.NewGuid(),
                    ExternalId = ext.Id,
                    Symbol = ext.Symbol,
                    Name = ext.Name,
                    Provider = ext.Provider,
                    Kind = ext.Kind
                });
            }
        }
    }

    public async Task<List<Instrument>> GetAllAsync()
    {
        return await _repo.GetAllAsync();
    }
}