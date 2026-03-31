using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Application.DTOs;
using MarketPriceApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.Services;

public class PriceService : IPriceService
{
    private readonly IPriceRepository _priceRepo;
    private readonly IInstrumentRepository _instrumentRepo;

    public PriceService(
        IPriceRepository priceRepo,
        IInstrumentRepository instrumentRepo)
    {
        _priceRepo = priceRepo;
        _instrumentRepo = instrumentRepo;
    }

    public async Task UpdatePriceAsync(
        string externalInstrumentId,
        decimal? last,
        decimal? bid,
        decimal? ask,
        DateTime timestamp)
    {
        var instruments = await _instrumentRepo.GetAllAsync();
        var instrument = instruments.FirstOrDefault(i => i.ExternalId == externalInstrumentId);

        if (instrument == null)
            return;

        var existing = await _priceRepo.GetByInstrumentIdAsync(instrument.Id);

        if (existing == null)
        {
            await _priceRepo.AddAsync(new Price
            {
                Id = Guid.NewGuid(),
                InstrumentId = instrument.Id,
                Last = last ?? 0,
                Bid = bid ?? 0,
                Ask = ask ?? 0,
                Timestamp = timestamp
            });
        }
        else
        {
            existing.Last = last ?? existing.Last;
            existing.Bid = bid ?? existing.Bid;
            existing.Ask = ask ?? existing.Ask;
            existing.Timestamp = timestamp;

            await _priceRepo.UpdateAsync(existing);
        }
    }

    public async Task<List<PriceDto>> GetPricesAsync(List<string> symbols)
    {
        var prices = await _priceRepo.GetBySymbolsAsync(symbols);

        return prices.Select(p => new PriceDto
        {
            Symbol = p.Instrument.Symbol,
            Last = p.Last,
            Timestamp = p.Timestamp
        }).ToList();
    }

    public async Task InitializePricesAsync(IFintachartsClient fintachartsClient)
    {
        var instruments = await _instrumentRepo.GetAllAsync();

        foreach (var instrument in instruments)
        {
            try
            {

                var lastPrice = await fintachartsClient.GetLastPriceAsync(instrument.ExternalId);

                if (lastPrice.HasValue)
                {
                    await UpdatePriceAsync(
                        instrument.ExternalId,
                        lastPrice.Value,
                        null,  
                        null,
                        DateTime.UtcNow
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[InitializePrices] Failed for {instrument.Symbol}: {ex.Message}");
            }
        }
    }
}
