namespace Stage1_Homework.Services.RentalPricing;

public class LaptopPricing : RentalPricingBase
{
    public override string Category => "laptop";
    protected override decimal DailyRate => 300m; //日租金
}