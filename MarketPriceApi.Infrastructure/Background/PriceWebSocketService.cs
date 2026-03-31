using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Application.Data;
using MarketPriceApi.Application.External;
using MarketPriceApi.Application.Services;
using MarketPriceApi.Infrastructure.Background.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MarketPriceApi.Infrastructure.Background;

public class PriceWebSocketService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IFintachartsAuthService _authService;
    private readonly IFintachartsClient _client;

    public PriceWebSocketService(
        IServiceScopeFactory scopeFactory,
        IFintachartsAuthService authService,
        IFintachartsClient client)
    {
        _scopeFactory = scopeFactory;
        _authService = authService;
        _client = client;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var token = await _authService.GetAccessTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                var wsUrl = $"wss://platform.fintacharts.com/api/streaming/ws/v1/realtime?token={token}";
                using var socket = new ClientWebSocket();
                await socket.ConnectAsync(new Uri(wsUrl), stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var priceService = scope.ServiceProvider.GetRequiredService<IPriceService>();

                await priceService.InitializePricesAsync(_client);

                var instruments = await dbContext.Instruments.ToListAsync(stoppingToken);
                if (instruments.Count == 0)
                {
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                foreach (var instrument in instruments)
                {
                    if (string.IsNullOrEmpty(instrument.Provider) || instrument.Provider == "Unknown")
                        instrument.Provider = "OANDA";
                }
                await dbContext.SaveChangesAsync(stoppingToken);

                foreach (var instrument in instruments)
                {
                    var subscribeMsg = new
                    {
                        type = "l1-subscription",
                        id = Guid.NewGuid().ToString(),
                        instrumentId = instrument.ExternalId,
                        provider = instrument.Provider,
                        subscribe = true,
                        kinds = new[] { "ask", "bid", "last" }
                    };

                    var json = JsonSerializer.Serialize(subscribeMsg);
                    var buffer = Encoding.UTF8.GetBytes(json);
                    await socket.SendAsync(buffer, WebSocketMessageType.Text, true, stoppingToken);
                }

                var recvBuffer = new byte[8192];
                while (!stoppingToken.IsCancellationRequested && socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(recvBuffer, stoppingToken);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", stoppingToken);
                        break;
                    }

                    var msgJson = Encoding.UTF8.GetString(recvBuffer, 0, result.Count);
                    if (string.IsNullOrEmpty(msgJson) || msgJson.TrimStart().StartsWith('<'))
                        continue;

                    try
                    {
                        var priceUpdate = JsonSerializer.Deserialize<PriceUpdateResponse>(msgJson);
                        if (priceUpdate?.Type != "l1-update")
                            continue;

                        foreach (var quote in priceUpdate.Quotes)
                        {
                            await priceService.UpdatePriceAsync(
                                quote.InstrumentId,
                                quote.Last,
                                quote.Bid,
                                quote.Ask,
                                DateTime.UtcNow
                            );
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            catch
            {
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
