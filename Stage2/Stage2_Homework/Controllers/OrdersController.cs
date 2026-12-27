using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage2_Homework.Data;
using Stage2_Homework.Dtos;
using Stage2_Homework.Entities;

namespace Stage2_Homework.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest req, bool fail = false)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();   // BEGIN
        Show? show = await _db.Shows.FindAsync(req.ShowId);
        if (show is null) return NotFound();
        bool isExistOrder = await _db.Orders.AnyAsync(o => o.ShowId == req.ShowId && o.BuyerEmail == req.BuyerEmail);
        if (isExistOrder) return Conflict("同場次、同 Email 已有訂單");
        if (show.RemainingQty < req.Quantity) return Conflict("剩餘票數不足");
        DateTime createdAt = DateTime.Now.ToUniversalTime();
        show.RemainingQty -= req.Quantity!.Value;
        await _db.SaveChangesAsync();
        if (fail) throw new InvalidOperationException("模擬：扣完庫存後程式出錯");
        Order newOrder = NewOrder(req, createdAt);
        _db.Orders.Add(newOrder);
        await _db.SaveChangesAsync();
        int newOrderId = newOrder.Id;
        _db.OrderLogs.Add(NewOrderLog(newOrderId, $"訂單 {newOrderId} 建立成功", createdAt));
        await _db.SaveChangesAsync();
        await tx.CommitAsync();                // COMMIT：到這裡兩筆才一起生效
        return Ok(new OrderDto(
            newOrderId,
            req.ShowId!.Value,
            req.BuyerEmail,
            req.Quantity!.Value,
            createdAt,
            show.RemainingQty
        ));
    }
    [HttpGet]
    public async Task<IActionResult> GetOrdersByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return BadRequest();
        List<OrderListDto> orderList = await _db.Orders
        .Where(o => o.BuyerEmail == email)
        .OrderBy(o => o.CreatedAt)
        .Select(o => new OrderListDto(o.Id, o.Show.Title, o.Quantity, o.CreatedAt))
        .ToListAsync();
        return Ok(orderList);
    }

    private static Order NewOrder(CreateOrderRequest req, DateTime createdAt)
    {
        return new Order
        {
            ShowId = req.ShowId!.Value,
            BuyerEmail = req.BuyerEmail,
            Quantity = req.Quantity!.Value,
            CreatedAt = createdAt
        };
    }
    private static OrderLog NewOrderLog(int orderId, string msg, DateTime createdAt)
    {
        return new OrderLog
        {
            OrderId = orderId,
            Message = msg,
            CreatedAt = createdAt
        };
    }

}
