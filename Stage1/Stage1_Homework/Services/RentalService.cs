using Stage1_Homework.Services.Interfaces;
using Stage1_Homework.Services.RentalPricing;

namespace Stage1_Homework.Services;

public class RentalService : IRentalService
{
    private readonly IRentalNotifier _notifier;

    private readonly List<RentalPricingBase> _pricingStrategies = new List<RentalPricingBase>
    {
        new ProjectorPricing(),
        new LaptopPricing(),
        new CameraPricing()
    };

    public RentalService(IRentalNotifier notifier)
    {
        _notifier = notifier;
    }

    public List<string> GetQuotes(int days)
    {
        return _pricingStrategies.Select(p => $"{p.Category} : {p.Calculate(days)}").ToList();
    }

    public async Task<string> RentAsync(string category, int days, string contact)
    {
        if (days < 1) days = 1; //最少算一天
        RentalPricingBase? rentItem = _pricingStrategies.FirstOrDefault(p => p.Category == category);
        if (rentItem == null) return $"{category} is not available for rent.";
        decimal fee = rentItem.Calculate(days);
        return await _notifier.NotifyAsync(contact, $"{category} rented for {days} days, total fee: {fee}");
    }
}