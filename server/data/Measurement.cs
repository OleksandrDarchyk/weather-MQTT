using Microsoft.EntityFrameworkCore;

namespace server;

[PrimaryKey(nameof(Id))]
public class Measurement
{
    public Guid Id { get; set; }
    public string StationId { get; set; } = "";
    public string SensorId { get; set; } = "";
    public DateTime Timestamp { get; set; }

    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public double Pressure { get; set; }
    public int LightLevel { get; set; }
}