using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage2_Homework.Data;
using Stage2_Homework.Dtos;
using Stage2_Homework.Entities;

namespace Stage2_Homework.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShowsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ShowsController(AppDbContext db)   // DI 注入，Scoped：一個 Request 一個
    {
        _db = db;
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ShowDto>> Update(int id, UpdateShowRequest request)
    {
        var updateShow = await _db.Shows.FindAsync(id);
        if (updateShow is null) return NotFound();

        updateShow.Title = request.Title;
        updateShow.StartTime = request.StartTime!.Value.ToUniversalTime();
        updateShow.TicketPrice = request.TicketPrice;

        await _db.SaveChangesAsync();
        return Ok(new ShowDto(updateShow.Id, updateShow.Title, updateShow.StartTime, updateShow.TicketPrice));
    }

}
