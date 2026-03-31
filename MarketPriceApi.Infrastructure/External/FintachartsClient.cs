using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Application.DTOs;
using MarketPriceApi.Application.DTOs.Response;
using MarketPriceApi.Infrastructure.Auth;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MarketPriceApi.Application.External;

public class FintachartsClient : IFintachartsClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly IFintachartsAuthService _authService;

    public FintachartsClient(HttpClient httpClient, IConfiguration config, IFintachartsAuthService authService)
    {
        _httpClient = httpClient;
        _config = config;
        _authService = authService;
    }

    private async Task<string> GetBearerTokenAsync()
    {
        var token = await _authService.GetAccessTokenAsync();
        if (string.IsNullOrEmpty(token))
            throw new Exception("Fintacharts access token is null or empty.");
        return token;
    }

    private async Task<T?> GetJsonAsync<T>(string url)
    {
        var token = await GetBearerTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _httpClient.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrEmpty(content) || content.TrimStart().StartsWith("<"))
            return default;

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Request failed: {content}");

        return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }

    public async Task<List<FintachartsInstrumentDto>> GetInstrumentsAsync(string? symbol = null, int? page = null, int? size = null)
    {
        string provider = "oanda";
        string kind = "forex";

        var queryParams = new List<string> { $"provider={provider}", $"kind={kind}" };

        if (!string.IsNullOrEmpty(symbol)) queryParams.Add($"symbol={symbol}");
        if (page.HasValue) queryParams.Add($"page={page.Value}");
        if (size.HasValue) queryParams.Add($"size={size.Value}");

        var url = $"{_config["FintachartsSettings:BaseUrl"]}/api/instruments/v1/instruments?{string.Join("&", queryParams)}";

        var result = await GetJsonAsync<FintachartsInstrumentResponse>(url);
        return result?.Data ?? new List<FintachartsInstrumentDto>();
    }

    public async Task<decimal?> GetLastPriceAsync(string instrumentId)
    {
        var url = $"{_config["FintachartsSettings:BaseUrl"]}/api/bars/v1/bars/count-back" +
                  $"?instrumentId={instrumentId}" +
                  $"&provider=oanda" +
                  $"&interval=1" +
                  $"&periodicity=minute" +
                  $"&barsCount=1";

        var result = await GetJsonAsync<BarsResponse>(url);
        return result?.Data?.FirstOrDefault()?.C;
    }
}