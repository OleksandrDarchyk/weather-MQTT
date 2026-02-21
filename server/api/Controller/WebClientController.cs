using Microsoft.AspNetCore.Mvc;
using server;
using StateleSSE.AspNetCore;
using StateleSSE.AspNetCore.EfRealtime;
using StateleSSE.AspNetCore.GroupRealtime;

namespace api.Controllers;

[ApiController]
public class WebClientController(
    ISseBackplane backplane,
    IRealtimeManager realtimeManager,
    MyDbContext db
) : RealtimeControllerBase(backplane)
{
    // GET /GetMeasurements?connectionId=...
    [HttpGet(nameof(GetMeasurements))]
    public async Task<RealtimeListenResponse<List<Measurement>>> GetMeasurements(string connectionId)
    {
        var group = "measurements";

        // 1) Додаємо клієнта (його connectionId) до групи "measurements"
        await backplane.Groups.AddToGroupAsync(connectionId, group);

        // 2) Підписуємо live query:
        //    якщо в БД є зміни Measurement -> робимо query і пушимо результат в SSE group
        realtimeManager.Subscribe<MyDbContext>(
            connectionId,
            group,
            criteria: snapshot => snapshot.HasChanges<Measurement>(),
            query: async context => context.Measurements.ToList()
        );

        // 3) Віддаємо "перший стан" одразу (щоб UI не був пустий)
        var initialData = db.Measurements.ToList();
        return new RealtimeListenResponse<List<Measurement>>(group, initialData);
    }
}