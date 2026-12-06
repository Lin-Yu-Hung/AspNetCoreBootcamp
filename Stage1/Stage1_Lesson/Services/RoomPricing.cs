namespace Stage1_Lesson.Services;

public abstract class RoomPricingBase
{
    public abstract string RoomType { get; }       // 子類別必須提供
    protected abstract decimal HourlyRate { get; } // 只開放給子類別
    public decimal Calculate(int hours)            // 所有子類別共用
    {
        if (hours < 1) hours = 1;                  // 最少算 1 小時
        decimal fee = HourlyRate * hours;
        if (hours >= 4) fee = fee * 0.9m;          // 4 小時以上打 9 折
        return fee;
    }
}

public class MeetingRoomPricing : RoomPricingBase
{
    public override string RoomType => "meeting";
    protected override decimal HourlyRate => 200m;
}
public class TrainingRoomPricing : RoomPricingBase
{
    public override string RoomType => "training";
    protected override decimal HourlyRate => 500m;
}