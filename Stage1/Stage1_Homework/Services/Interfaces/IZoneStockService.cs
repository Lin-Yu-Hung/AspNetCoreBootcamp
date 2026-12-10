namespace Stage1_Homework.Services.Interfaces;

public interface IZoneStockService
{
    int Remaining();
    void Reset(int totalStock);
    bool TryReserveUnsafe(int quantity);
    bool TryReserveSafe(int quantity);
}
