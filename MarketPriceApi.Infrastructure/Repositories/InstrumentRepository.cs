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

public class InstrumentRepository : IInstrumentRepository
{
    private readonly AppDbContext _db;

    public InstrumentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Instrument>> GetAllAsync()
    {
        return await _db.Instruments.ToListAsync();
    }

    public async Task<bool> ExistsByExternalIdAsync(string externalId)
    {
        return await _db.Instruments
            .AnyAsync(x => x.ExternalId == externalId);
    }

    public async Task AddAsync(Instrument instrument)
    {
        await _db.Instruments.AddAsync(instrument);
        await _db.SaveChangesAsync();
    }
}