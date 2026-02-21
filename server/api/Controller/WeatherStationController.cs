// ExampleApp.GettingStarted/WeatherStationController.cs

using System.Text.Json;
using Mqtt.Controllers;
using server;


public class WeatherStationController(ILogger<WeatherStationController> logger,
    MyDbContext db) : MqttController
{
    [MqttRoute("station/olek1/sensor/{sensorId}/telemetry")]
    public async Task HandleTelemetry(string sensorId, SensorTelemetry data)
    {
        logger.LogInformation("Sensor: " + sensorId + ", data: " + JsonSerializer.Serialize(data));

        db.Measurements.Add(new Measurement
        {
            Id = Guid.NewGuid(),
            StationId = data.StationId,
            SensorId = sensorId,
            Timestamp = data.Timestamp,
            Temperature = data.Temperature,
            Humidity = data.Humidity,
            Pressure = data.Pressure,
            LightLevel = data.LightLevel
        });

        await db.SaveChangesAsync();
    }
}

public record SensorTelemetry(
    string SensorId,
    string SensorName,
    string StationId,
    DateTime Timestamp,
    double Temperature,
    double Humidity,
    double Pressure,
    int LightLevel,
    string Status);