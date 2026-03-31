using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Application.Data;
using MarketPriceApi.Application.External;
using MarketPriceApi.Application.Services;
using MarketPriceApi.Infrastructure.Auth;
using MarketPriceApi.Infrastructure.Background;
using MarketPriceApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddHttpClient<IFintachartsClient, FintachartsClient>();
builder.Services.AddHttpClient<IFintachartsAuthService, FintachartsAuthService>();

builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddScoped<IPriceRepository, PriceRepository>();
builder.Services.AddScoped<IInstrumentService, InstrumentService>();
builder.Services.AddScoped<IInstrumentRepository, InstrumentRepository>();

builder.Services.AddHostedService<InstrumentSyncBackgroundService>();
builder.Services.AddHostedService<PriceWebSocketService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
