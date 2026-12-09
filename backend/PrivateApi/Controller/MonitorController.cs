using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Monitor.Domain;
using PrivateApi.Hubs;

namespace PrivateApi.Controller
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
        public async Task<IActionResult> ReceiveMetric([FromBody] Metric metric)
        {
            Console.WriteLine($"monitor controller received metric. {metric.MetricName}");

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                new
                {
                    Message = "metric APIからの通知",
                    ReceivedAt = DateTimeOffset.Now,
                    Data = metric.MetricName,
                }
            );

            return Ok(new { received = true });
        }

        [HttpPost("api/monitor/event")]
        public async Task<IActionResult> ReceiveEvent([FromBody] Event e)
        {
            Console.WriteLine($"monitor controller event. {e.EventName}");

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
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
