namespace Stage1_Homework.Services.Interfaces;


public interface ITicketOrderService
{
    string PlaceOrder(string zone, int quantity);
}