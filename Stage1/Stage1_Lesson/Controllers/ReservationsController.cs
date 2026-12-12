using Microsoft.AspNetCore.Mvc;
using Stage1_Lesson.Models;
using Stage1_Lesson.Services;

namespace Stage1_Lesson.Controllers;

[ApiController]
[Route("api/[controller]")]   // → api/reservations
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    // GET api/reservations
    [HttpGet]
    [ProducesResponseType(typeof(List<ReservationDto>), StatusCodes.Status200OK)]
    public ActionResult<List<ReservationDto>> GetAll()
    {
        return Ok(_reservationService.GetAll());
    }

    // GET api/reservations/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ReservationDto> GetById(int id)
    {
        var reservation = _reservationService.GetById(id);
        if (reservation is null) return NotFound();
        return Ok(reservation);
    }

    // POST api/reservations
    [HttpPost]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<ReservationDto> Create([FromBody] CreateReservationRequest request)
    {
        // 能執行到這裡，代表 DTO 驗證已經通過（[ApiController] 先擋掉不合法的請求）
        var created = _reservationService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // DELETE api/reservations/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Cancel(int id)
    {
        bool isRemoved = _reservationService.Cancel(id);
        return isRemoved ? NoContent() : NotFound();
    }

    // GET api/reservations/boom：示範未預期錯誤
    [HttpGet("boom")]
    public IActionResult Boom()
    {
        throw new InvalidOperationException("模擬 Bug：Host=10.0.0.5;Password=SuperSecret");
    }
}