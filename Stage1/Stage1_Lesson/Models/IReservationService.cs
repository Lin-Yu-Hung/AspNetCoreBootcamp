using Stage1_Lesson.Models;

namespace Stage1_Lesson.Services;

public interface IReservationService
{
    List<ReservationDto> GetAll();
    ReservationDto? GetById(int id);
    ReservationDto Create(CreateReservationRequest request);
    bool Cancel(int id);
}