using Microsoft.AspNetCore.Mvc;
using server;
using StateleSSE.AspNetCore;
using StateleSSE.AspNetCore.EfRealtime;

namespace api.Controllers;

[ApiController]
public class MeasurementsRealtimeController(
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

        // 1) “прикріплюємо” SSE connectionId до групи measurements
        await backplane.Groups.AddToGroupAsync(connectionId, group);

        // 2) Live query: якщо Measurement змінився → виконай query → пошли по SSE в group
        realtimeManager.Subscribe<MyDbContext>(
            connectionId,
            group,
            criteria: snapshot => snapshot.HasChanges<Measurement>(),
            query: async ctx => ctx.Measurements.ToList()
        );

        // 3) Віддай початковий стан (щоб UI мав дані одразу)
        return new RealtimeListenResponse<List<Measurement>>(group, db.Measurements.ToList());
    }
}