using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stage1_Homework.Options;
using Stage1_Homework.Services.Interfaces;
namespace Stage1_Homework.Controllers;

[ApiController]
[Route("[controller]")]
public class TicketingController : ControllerBase
{
    private readonly TicketingOptions _ticketingOptions;
    private readonly ITicketOrderService _ticketOrderService;

    public TicketingController(IOptions<TicketingOptions> ticketingOptions, ITicketOrderService ticketOrderService)
    {
        _ticketingOptions = ticketingOptions.Value;
        _ticketOrderService = ticketOrderService;
    }

    [HttpGet("rules")]
    public TicketingOptions ShowOptions()
    {
        return _ticketingOptions;
    }
    [HttpGet("order")]
    public string PlaceOrder(string zone, int quantity)
    {
        return _ticketOrderService.PlaceOrder(zone, quantity);
    }
}