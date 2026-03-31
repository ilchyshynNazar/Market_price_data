using MarketPriceApi.Application.Abstraction;
using MarketPriceApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MarketPriceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstrumentsController : ControllerBase
{
    private readonly IInstrumentService _instrumentService;

    public InstrumentsController(IInstrumentService instrumentService)
    {
        _instrumentService = instrumentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Instrument>>> GetAll()
    {
        var instruments = await _instrumentService.GetAllAsync();
        return Ok(instruments); 
    }
}
