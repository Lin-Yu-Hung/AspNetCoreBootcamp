using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage2_Lesson.Data;
using Stage2_Lesson.Dtos;
using Stage2_Lesson.Entities;

namespace Stage2_Lesson.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _db;

    public EventsController(AppDbContext db)   // DI 注入，Scoped：一個 Request 一個
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(CreateEventRequest request)
    {
        var ev = new Event
        {
            Title = request.Title,
            StartTime = request.StartTime!.Value.ToUniversalTime()
        };

        _db.Events.Add(ev);              // ① 放進追蹤清單，此時 ev.Id 還是 0
        await _db.SaveChangesAsync();    // ② 真的 INSERT；DB 產生 Id，EF 回填到 ev.Id

        return Ok(new EventDto(ev.Id, ev.Title, ev.StartTime));
    }

    [HttpGet]
    public async Task<ActionResult<List<EventDto>>> GetAll(string? keyword = null, bool upcomingOnly = false)
    {
        var query = _db.Events.AsNoTracking();            // 只讀，不追蹤

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(e => e.Title.Contains(keyword));      // 疊一層條件

        if (upcomingOnly)
            query = query.Where(e => e.StartTime > DateTime.UtcNow);  // 再疊一層

        var list = await query
            .OrderBy(e => e.StartTime)
            .Select(e => new EventDto(e.Id, e.Title, e.StartTime))
            .ToListAsync();                                // ← 到這裡才送一條 SQL

        return Ok(list);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        var ev = await _db.Events.FindAsync(id);   // 依主鍵查，找不到回 null
        if (ev is null) return NotFound();

        return Ok(new EventDto(ev.Id, ev.Title, ev.StartTime));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventDto>> Update(int id, UpdateEventRequest request)
    {
        var ev = await _db.Events.FindAsync(id);
        if (ev is null) return NotFound();

        ev.Title = request.Title;                                  // 只是改記憶體裡的物件，EF 偷偷記下「Title 變了」
        ev.StartTime = request.StartTime!.Value.ToUniversalTime();
        await _db.SaveChangesAsync();                              // 這裡才 UPDATE

        return Ok(new EventDto(ev.Id, ev.Title, ev.StartTime));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _db.Events.FindAsync(id);
        if (ev is null) return NotFound();

        _db.Events.Remove(ev);             // 標記為待刪除
        await _db.SaveChangesAsync();      // 這裡才 DELETE

        return NoContent();                // 204：成功但沒有內容
    }
    [HttpPost("{eventId:int}/zones")]
    public async Task<IActionResult> CreateZone(int eventId, CreateZoneRequest request)
    {
        var exists = await _db.Events.AnyAsync(e => e.Id == eventId);   // 只問「有沒有」，不用把整筆撈回來
        if (!exists) return NotFound();

        var zone = new TicketZone
        {
            EventId = eventId,                  // 直接設 FK，不用先載入 Event 物件
            Name = request.Name,
            Price = request.Price,
            TotalQty = request.TotalQty,
            RemainingQty = request.TotalQty     // 剛建立時，剩餘 ＝ 總量
        };

        _db.TicketZones.Add(zone);
        await _db.SaveChangesAsync();

        return Ok(new { zone.Id, zone.Name, zone.Price, zone.TotalQty, zone.RemainingQty });
    }
    [HttpGet("with-zones-n1")]
    public async Task<ActionResult<List<EventWithZonesDto>>> GetWithZonesN1()
    {
        var events = await _db.Events.AsNoTracking().OrderBy(e => e.Id).ToListAsync();
        var result = new List<EventWithZonesDto>();

        foreach (var e in events)   // 等於 TS 的 for (const e of events)
        {
            var zones = await _db.TicketZones.AsNoTracking()
                .Where(z => z.EventId == e.Id)
                .Select(z => new ZoneDto(z.Id, z.Name, z.Price, z.RemainingQty))
                .ToListAsync();

            result.Add(new EventWithZonesDto(e.Id, e.Title, zones));
        }

        return Ok(result);
    }

    [HttpGet("with-zones-include")]
    public async Task<ActionResult<List<EventWithZonesDto>>> GetWithZonesInclude()
    {
        var result = await _db.Events
        .OrderBy(e => e.Id)
        .Select(e => new EventWithZonesDto(
            e.Id,
            e.Title,
            e.TicketZones.Select(z => new ZoneDto(z.Id, z.Name, z.Price, z.RemainingQty)).ToList()
        ))
        .ToListAsync();   // 到這裡才送 SQL

        return Ok(result);
    }
}