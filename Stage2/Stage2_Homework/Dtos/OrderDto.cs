namespace Stage2_Homework.Dtos;

public record OrderDto(int Id, int ShowId, string BuyerEmail, int Quantity, DateTime CreatedAt, int RemainingQty);
