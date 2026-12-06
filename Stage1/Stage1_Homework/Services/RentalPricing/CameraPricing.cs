namespace Stage1_Homework.Services.RentalPricing;

public class CameraPricing : RentalPricingBase
{
    public override string Category => "camera";
    protected override decimal DailyRate => 800m; //日租金
}