namespace Stage1_Homework.Services.Interfaces;

public interface IRentalService
{
    List<string> GetQuotes(int days);
    Task<string> RentAsync(string category, int days, string contact);
}