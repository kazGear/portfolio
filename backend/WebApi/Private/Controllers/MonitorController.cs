using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Monitor.Domain;
using WebApi.Private.Hubs;

namespace WebApi.Private.Controllers
{
    [ApiController]
    public class MonitorController : ControllerBase
    {
        private readonly IHubContext<MonitorHub> _hubContext;

        public MonitorController(IHubContext<MonitorHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost("api/monitor/metric")]
        public async Task<IActionResult> ReceiveMetric([FromBody] IList<Metric> metrics)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveMetric", metrics);

            return Ok(new { received = true });
        }

        [HttpPost("api/monitor/event")]
        public async Task<IActionResult> ReceiveEvent([FromBody] Event e)
        {
            Console.WriteLine($"monitor controller event. {e.Message}");

            await _hubContext.Clients.All.SendAsync(
                "ReceiveEvent",
                new
                {
                    Message = "event APIからの通知",
                    ReceivedAt = DateTimeOffset.Now,
                    Data = e.EventName,
                }
            );

            return Ok(new { received = true });
        }
    }
}
