using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Services;

// 會造成 race condition 且 server 之間不會知道彼此的 remaining，除非用 db 紀錄
public class ZoneStockService : IZoneStockService
{
    private int _remaining;
    private readonly object _lockObject = new();
    public int Remaining() => _remaining;
    public void Reset(int totalStock)
    {
        _remaining = totalStock;
    }
    public bool TryReserveUnsafe(int quantity)
    {
        bool canReserve = quantity <= _remaining;
        if (canReserve)
        {
            Thread.Sleep(1);
            _remaining -= quantity;
            return true;
        }
        return false;
    }
    public bool TryReserveSafe(int quantity)
    {
        lock (_lockObject)
        {
            bool canReserve = quantity <= _remaining;
            if (canReserve)
            {
                Thread.Sleep(1);
                _remaining -= quantity;
                return true;
            }
            return false;
        }
    }
}
