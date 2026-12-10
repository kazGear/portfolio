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
        public async Task<IActionResult> ReceiveMetric([FromBody] IList<Metric> metrics)
        {
            // TODO あとで消す
            Console.WriteLine("proc count: " + metrics.Where(e => e.Category == "process").Count());
            foreach (var metric in metrics)
            {
                Console.WriteLine(metric);
            }

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMetric",
                new
                {
                    Message = "metric APIからの通知",
                    ReceivedAt = DateTimeOffset.Now,
                    Data = metrics,
                }
            );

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
