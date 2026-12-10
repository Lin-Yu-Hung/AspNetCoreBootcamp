using Microsoft.AspNetCore.Mvc;
using Stage1_Homework.Models;
using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketRaceController : ControllerBase
    {
        private readonly IZoneStockService _zoneStockService;

        public TicketRaceController(IZoneStockService zoneStockService)
        {
            _zoneStockService = zoneStockService;
        }

        [HttpGet("unsafe")]
        public async Task<TicketRaceResultDto> TryReserveUnsafe(int totalStock = 50, int buyers = 30, int quantity = 2)
        {
            _zoneStockService.Reset(totalStock);
            List<Task<bool>> tasks = new List<Task<bool>>();
            for (int i = 0; i < buyers; i++)
            {
                tasks.Add(Task.Run(() => _zoneStockService.TryReserveUnsafe(quantity)));
            }
            bool[] results = await Task.WhenAll(tasks);
            int successBuyers = results.Count(x => x);
            return new TicketRaceResultDto(
                Mode: "unsafe",
                TotalStock: totalStock,
                Buyers: buyers,
                QuantityPerBuyer: quantity,
                SuccessCount: successBuyers,
                Remaining: _zoneStockService.Remaining()
            );
        }
        [HttpGet("safe")]
        public async Task<TicketRaceResultDto> TryReserveSafe(int totalStock = 50, int buyers = 30, int quantity = 2)
        {
            _zoneStockService.Reset(totalStock);
            List<Task<bool>> tasks = new List<Task<bool>>();
            for (int i = 0; i < buyers; i++)
            {
                tasks.Add(Task.Run(() => _zoneStockService.TryReserveSafe(quantity)));
            }
            bool[] results = await Task.WhenAll(tasks);
            int successBuyers = results.Count(x => x);
            return new TicketRaceResultDto(
                Mode: "safe",
                TotalStock: totalStock,
                Buyers: buyers,
                QuantityPerBuyer: quantity,
                SuccessCount: successBuyers,
                Remaining: _zoneStockService.Remaining()
            );
        }
        [HttpGet("stock")]
        public int Remaining()
        {
            return _zoneStockService.Remaining();
        }

    }
}
