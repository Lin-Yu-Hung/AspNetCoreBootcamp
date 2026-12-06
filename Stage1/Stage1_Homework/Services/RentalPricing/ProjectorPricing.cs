namespace Stage1_Homework.Services.RentalPricing;

public class ProjectorPricing : RentalPricingBase
{
    public override string Category => "projector";
    protected override decimal DailyRate => 500m; //日租金
}