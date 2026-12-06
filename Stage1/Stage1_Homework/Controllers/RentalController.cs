using Microsoft.AspNetCore.Mvc;
using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Controllers;

[ApiController]
[Route("[controller]")]
public class RentalController : ControllerBase
{
    private readonly IRentalService _rentalService;

    public RentalController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    [HttpGet("quote")]
    public List<string> GetQuotes(int days)
    {
        return _rentalService.GetQuotes(days);
    }

    [HttpGet("rent")]
    public async Task<string> RentAsync(string category, int days, string contact)
    {
        return await _rentalService.RentAsync(category, days, contact);
    }
}