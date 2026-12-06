namespace Stage1_Homework.Services.RentalPricing;

public abstract class RentalPricingBase
{
    public abstract string Category { get; }
    protected abstract decimal DailyRate { get; } //日租金
    public decimal Calculate(int days)
    {
        if (days < 1) days = 1; //最少算一天
        if (days < 7) return DailyRate * days; //少於 7 天，直接計算
        else return DailyRate * days * 0.8m; //7 天以上打 8 折
    }
}