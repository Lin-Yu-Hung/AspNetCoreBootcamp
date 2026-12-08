using Microsoft.Extensions.Options;
using Stage1_Homework.Options;
using Stage1_Homework.Services.Interfaces;

namespace Stage1_Homework.Services;

public class TicketOrderService : ITicketOrderService
{
    private readonly TicketingOptions _options;
    public TicketOrderService(IOptions<TicketingOptions> options)
    {
        _options = options.Value;
    }

    public string PlaceOrder(string zone, int quantity)
    {
        if (quantity < 1 || quantity > _options.MaxTicketsPerOrder)
        {
            return $"購買張數需介於 1～{_options.MaxTicketsPerOrder} 張";
        }
        else
        {
            var paymentDeadline = DateTime.Now.AddMinutes(_options.PaymentDeadlineMinutes);
            return $"{_options.EventName}｜{zone} 區 {quantity} 張，下單成功！請於 {paymentDeadline:yyyy-MM-dd HH:mm} 前完成付款（{_options.PaymentDeadlineMinutes} 分鐘內）";
        }

    }
}