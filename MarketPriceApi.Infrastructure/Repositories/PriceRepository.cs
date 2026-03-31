using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Application.Data;
using MarketPriceApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Infrastructure.Repositories;

public class PriceRepository : IPriceRepository
{
    private readonly AppDbContext _db;

    public PriceRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Price?> GetByInstrumentIdAsync(Guid instrumentId)
    {
        return await _db.Prices
            .FirstOrDefaultAsync(p => p.InstrumentId == instrumentId);
    }

    public async Task AddAsync(Price price)
    {
        await _db.Prices.AddAsync(price);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Price price)
    {
        _db.Prices.Update(price);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Price>> GetBySymbolsAsync(List<string> symbols)
    {
        return await _db.Prices
            .Include(p => p.Instrument)
            .Where(p => symbols.Contains(p.Instrument.Symbol))
            .ToListAsync();
    }
}
