using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage2_Homework.Data;
using Stage2_Homework.Dtos;
using Stage2_Homework.Entities;

namespace Stage2_Homework.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VenuesController : ControllerBase
{
    private readonly AppDbContext _db;
    public VenuesController(AppDbContext db)   // DI 注入，Scoped：一個 Request 一個
    {
        _db = db;
    }
    [HttpPost]
    public async Task<ActionResult<VenueDto>> Create(CreateVenueRequest request)
    {
        var newVenue = new Venue
        {
            Name = request.Name,
            City = request.City
        };
        _db.Venues.Add(newVenue);
        await _db.SaveChangesAsync();
        return Ok(new VenueDto(newVenue.Id, newVenue.Name, newVenue.City));
    }
    [HttpGet]
    public async Task<ActionResult<List<VenueDto>>> GetVenueList(string? city = null)
    {
        var query = _db.Venues.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(e => e.City == city);

        List<VenueDto> venueList = await query
        .OrderBy(v => v.Id)
        .Select(v => new VenueDto(v.Id, v.Name, v.City))
        .ToListAsync();

        return venueList;
    }
    [HttpPost("{venueId:int}/shows")]
    public async Task<ActionResult<ShowDto>> Create(int venueId, CreateShowRequest request)
    {
        bool hasVenue = await _db.Venues.AnyAsync(v => v.Id == venueId);
        if (!hasVenue) return NotFound();
        var newShow = new Show
        {
            Title = request.Title,
            StartTime = request.StartTime!.Value.ToUniversalTime(),
            TicketPrice = request.TicketPrice,
            VenueId = venueId
        };
        _db.Shows.Add(newShow);
        await _db.SaveChangesAsync();
        return Ok(new ShowDto(newShow.Id, newShow.Title, newShow.StartTime, newShow.TicketPrice));
    }

    [HttpGet("with-shows")]
    public async Task<ActionResult<List<VenueWithShowsDto>>> GetVenuesWithShowList()
    {
        var result = await _db.Venues
        .OrderBy(v => v.Id)
        .Select(v => new VenueWithShowsDto(
            v.Id,
            v.Name,
            v.City,
            v.Shows.Select(s => new ShowDto(s.Id, s.Title, s.StartTime, s.TicketPrice)).ToList()
        )).ToListAsync();   // 到這裡才送 SQL
        return Ok(result); ;
    }
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteVenue(int id)
    {
        Venue? targetVenue = await _db.Venues.FindAsync(id);
        if (targetVenue == null) return NotFound();
        bool targetVenueHasShowList = await _db.Shows.AnyAsync(s => s.VenueId == id);
        if (targetVenueHasShowList) return Conflict();
        _db.Venues.Remove(targetVenue);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
