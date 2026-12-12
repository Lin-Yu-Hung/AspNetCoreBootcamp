using Microsoft.AspNetCore.Mvc;
using Stage1_Homework.Models;
using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Controllers;

[ApiController]
[Route("api/[controller]")]   // → api/zones
public class ZonesController : ControllerBase
{
    private readonly IOrderService _orderService;
    public ZonesController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    [HttpGet]
    [ProducesResponseType(typeof(List<ZoneDto>), StatusCodes.Status200OK)]
    public ActionResult<List<ZoneDto>> GetZones()
    {
        return Ok(_orderService.GetZones());
    }
}
