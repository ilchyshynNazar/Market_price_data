using MarketPriceApi.Application.Abstraction;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MarketPriceApi.Infrastructure.Auth;

public class FintachartsAuthService : IFintachartsAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    private string? _accessToken;
    private string? _refreshToken;
    private DateTime _expiresAt;

    private readonly SemaphoreSlim _lock = new(1, 1);

    public FintachartsAuthService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<string> GetAccessTokenAsync()
    {
        if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _expiresAt)
            return _accessToken;

        await _lock.WaitAsync();
        try
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _expiresAt)
                return _accessToken;

            if (!string.IsNullOrEmpty(_refreshToken))
            {
                var refreshed = await TryRefreshToken();
                if (refreshed)
                    return _accessToken!;
            }

            await LoginAsync();
            return _accessToken!;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task LoginAsync()
    {
        var username = _config["FintachartsSettings:Username"];
        var password = _config["FintachartsSettings:Password"];

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "password"),
            new KeyValuePair<string, string>("client_id", "app-cli"),
            new KeyValuePair<string, string>("username", username),
            new KeyValuePair<string, string>("password", password)
        });

        var realm = _config["FintachartsSettings:Realm"] ?? "fintatech";
        var tokenUrl = $"{_config["FintachartsSettings:BaseUrl"]}/identity/realms/{realm}/protocol/openid-connect/token";

        using var response = await _httpClient.PostAsync(tokenUrl, content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Login failed: {responseBody}");

        var json = JsonSerializer.Deserialize<JsonElement>(responseBody);

        _accessToken = json.GetProperty("access_token").GetString();
        _refreshToken = json.GetProperty("refresh_token").GetString();

        var expiresIn = json.GetProperty("expires_in").GetInt32();

        _expiresAt = DateTime.UtcNow.AddSeconds(expiresIn - 60);
    }

    private async Task<bool> TryRefreshToken()
    {
        try
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "refresh_token"),
                new KeyValuePair<string, string>("client_id", "app-cli"),
                new KeyValuePair<string, string>("refresh_token", _refreshToken!)
            });

            var tokenUrl = $"{_config["FintachartsSettings:BaseUrl"]}/identity/realms/fintatech/protocol/openid-connect/token";

            using var response = await _httpClient.PostAsync(tokenUrl, content);

            if (!response.IsSuccessStatusCode)
                return false;

            var json = JsonSerializer.Deserialize<JsonElement>(
                await response.Content.ReadAsStringAsync());

            _accessToken = json.GetProperty("access_token").GetString();
            _refreshToken = json.GetProperty("refresh_token").GetString();

            var expiresIn = json.GetProperty("expires_in").GetInt32();
            _expiresAt = DateTime.UtcNow.AddSeconds(expiresIn - 60);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
