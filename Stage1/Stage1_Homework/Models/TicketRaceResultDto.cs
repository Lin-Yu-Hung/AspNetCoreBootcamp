namespace Stage1_Homework.Models;

public record TicketRaceResultDto(
    string Mode,
    int TotalStock,
    int Buyers,
    int QuantityPerBuyer,
    int SuccessCount,
    int Remaining
)
{
    public int SoldTickets => SuccessCount * QuantityPerBuyer;
}
