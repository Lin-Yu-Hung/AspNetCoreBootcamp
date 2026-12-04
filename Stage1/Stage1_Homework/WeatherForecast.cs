namespace Stage1_Homework;

public class WeatherForecast
{
    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

    public string? Summary { get; set; }

    public int Humidity { get; set; }

    public bool IsHot => TemperatureC >= 30;

}
