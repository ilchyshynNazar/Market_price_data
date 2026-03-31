using MarketPriceApi.Application.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace MarketPriceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricesController : ControllerBase
{
    private readonly IPriceService _priceService;

    public PricesController(IPriceService priceService)
    {
        _priceService = priceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPrices([FromQuery] string symbols)
    {
        if (string.IsNullOrWhiteSpace(symbols))
        {
            return BadRequest("Symbols query parameter is required.");
        }

        var symbolList = symbols
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToUpper())
            .ToList();

        if (!symbolList.Any())
        {
            return BadRequest("No valid symbols provided.");
        }

        var prices = await _priceService.GetPricesAsync(symbolList);

        if (prices == null || !prices.Any())
        {
            return NotFound("No prices found for given symbols.");
        }

        return Ok(prices);
    }
}