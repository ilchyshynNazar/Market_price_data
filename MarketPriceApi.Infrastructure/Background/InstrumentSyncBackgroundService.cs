using MarketPriceApi.Application.Abstraction;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPriceApi.Infrastructure.Background;

public class InstrumentSyncBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<InstrumentSyncBackgroundService> _logger;

    public InstrumentSyncBackgroundService(IServiceProvider serviceProvider,
        ILogger<InstrumentSyncBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Instrument sync background service started.");

        await SyncInstruments();

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            await SyncInstruments();
        }
    }

    private async Task SyncInstruments()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var instrumentService = scope.ServiceProvider.GetRequiredService<IInstrumentService>();

            await instrumentService.SyncInstrumentsAsync();
            _logger.LogInformation("Instruments synced successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing instruments.");
        }
    }
}
