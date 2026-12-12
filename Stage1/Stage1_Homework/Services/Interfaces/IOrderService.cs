using Stage1_Homework.Models;

namespace Stage1_Homework.Services.Interfaces;

public interface IOrderService
{
    List<ZoneDto> GetZones();
    List<OrderDto> GetAll();
    OrderDto? GetById(int id);
    OrderDto Create(CreateOrderRequest request);
    bool Cancel(int id);
}
