using Microsoft.AspNetCore.Mvc;
using Stage2_Lesson.Data;
using Stage2_Lesson.Dtos;
using Stage2_Lesson.Entities;

namespace Stage2_Lesson.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    // 錯誤示範：兩次 SaveChangesAsync，中間沒有交易保護
    [HttpPost("no-transaction")]
    public async Task<IActionResult> CreateWithoutTransaction(CreateOrderRequest request, bool fail = false)
    {
        var zone = await _db.TicketZones.FindAsync(request.TicketZoneId!.Value);
        if (zone is null) return NotFound();

        var quantity = request.Quantity!.Value;
        if (zone.RemainingQty < quantity) return Conflict("庫存不足");

        zone.RemainingQty -= quantity;
        await _db.SaveChangesAsync();          // ① 扣庫存，這一刻已經永久寫入

        if (fail) throw new InvalidOperationException("模擬：扣完庫存後程式出錯");

        var order = NewOrder(request, zone);
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();          // ② 建訂單

        return Ok(new { order.Id, zone.RemainingQty });
    }

    // 正確版本：兩次寫入包在同一個交易
    [HttpPost("transaction")]
    public async Task<IActionResult> CreateWithTransaction(CreateOrderRequest request, bool fail = false)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();   // BEGIN

        var zone = await _db.TicketZones.FindAsync(request.TicketZoneId!.Value);
        if (zone is null) return NotFound();

        var quantity = request.Quantity!.Value;
        if (zone.RemainingQty < quantity) return Conflict("庫存不足");

        zone.RemainingQty -= quantity;
        await _db.SaveChangesAsync();          // ① 送出 UPDATE，但還沒 COMMIT

        if (fail) throw new InvalidOperationException("模擬：扣完庫存後程式出錯");

        var order = NewOrder(request, zone);
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();          // ② 送出 INSERT，一樣還沒 COMMIT

        await tx.CommitAsync();                // COMMIT：到這裡兩筆才一起生效

        return Ok(new { order.Id, zone.RemainingQty });
    }

    private static Order NewOrder(CreateOrderRequest request, TicketZone zone) => new()
    {
        TicketZoneId = zone.Id,
        BuyerEmail = request.BuyerEmail,
        Quantity = request.Quantity!.Value,
        CreatedAt = DateTime.UtcNow
    };
}
