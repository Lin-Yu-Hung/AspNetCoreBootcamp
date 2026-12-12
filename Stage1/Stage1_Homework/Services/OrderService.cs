using Microsoft.Extensions.Options;
using Stage1_Homework.Exceptions;
using Stage1_Homework.Models;
using Stage1_Homework.Options;
using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Services;

// 記憶體當資料庫 → 註冊成 Singleton，讀寫都要包在 lock 裡（詳見作業規格 D）
public class OrderService : IOrderService
{
    private readonly List<Zone> _zones = new List<Zone>
    {
        new Zone { Code = "A", Remaining = 10 },
        new Zone { Code = "B", Remaining = 3 },
        new Zone { Code = "C", Remaining = 0 },
    };
    private readonly IOptions<TicketingOptions> _options;
    private readonly List<OrderDto> _orders = new List<OrderDto>
    { };
    private readonly object _lock = new();
    private int _nextId = 1;
    public OrderService(IOptions<TicketingOptions> options)
    {
        _options = options;
    }
    public List<ZoneDto> GetZones()
    {
        lock (_lock)
        {
            return _zones.Select(z => new ZoneDto(z.Code, z.Remaining)).ToList();
        }
    }
    public List<OrderDto> GetAll()
    {
        lock (_lock)
        {
            return _orders.ToList();
        }
    }
    public OrderDto? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }
    }
    public OrderDto Create(CreateOrderRequest request)
    {
        lock (_lock)
        {
            bool existsZone = _zones.Any(z => z.Code == request.ZoneCode);
            if (!existsZone) throw new BusinessException($"查無票區 {request.ZoneCode}", "INVALID_ZONE", StatusCodes.Status400BadRequest);

            bool isDuplicated = _orders.Any(o => o.Email == request.Email && o.ZoneCode == request.ZoneCode);
            if (isDuplicated) throw new BusinessException($"{request.Email} 已購買過 {request.ZoneCode} 區", "DUPLICATE_ORDER", StatusCodes.Status409Conflict);
            Zone targetZone = _zones.First(z => z.Code == request.ZoneCode);
            bool hasEnoughRemaining = targetZone.Remaining >= request.Quantity; // 剩餘張數 >= 購買張數
            if (!hasEnoughRemaining) throw new BusinessException(
                $"{request.ZoneCode} 區剩餘 {targetZone.Remaining} 張，不足 {request.Quantity} 張",
                "ZONE_SOLD_OUT",
                StatusCodes.Status409Conflict
            );
            int paymentDeadline = _options.Value.PaymentDeadlineMinutes;
            DateTime now = DateTime.UtcNow;
            OrderDto newOrder = new OrderDto(_nextId++, request.ZoneCode, (int)request.Quantity!, request.Email, now, now.AddMinutes(paymentDeadline));
            targetZone.Remaining = (int)(targetZone.Remaining - request.Quantity);
            _orders.Add(newOrder);
            return newOrder;
        }

    }
    public bool Cancel(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return false;
            Zone targetZone = _zones.First(z => z.Code == order.ZoneCode);
            targetZone.Remaining += order.Quantity;
            _orders.Remove(order);
            return true;
        }
    }
}
