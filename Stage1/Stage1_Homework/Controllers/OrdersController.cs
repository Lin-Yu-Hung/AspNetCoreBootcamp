using Microsoft.AspNetCore.Mvc;
using Stage1_Homework.Models;
using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Controllers;

[ApiController]
[Route("api/[controller]")]   // → api/orders
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    public ActionResult<List<OrderDto>> GetOrders()
    {
        return Ok(_orderService.GetAll());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(void), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetOrderById(int id)
    {
        var order = _orderService.GetById(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        // 能執行到這裡，代表 DTO 驗證已經通過（[ApiController] 先擋掉不合法的請求）

        var order = _orderService.Create(request);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    // DELETE api/orders/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Cancel(int id)
    {
        bool isRemoved = _orderService.Cancel(id);
        return isRemoved ? NoContent() : NotFound();
    }

    [ProducesResponseType(500)]
    [HttpGet("boom")]
    public IActionResult Boom()
    {
        throw new InvalidOperationException("模擬 Bug：Host=10.0.0.5;Password=Secret123");
    }
}
