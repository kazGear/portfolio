using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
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

        [HttpPost("api/monitor")]
        public async Task<IActionResult> Monitor([FromBody]int data)
        {
            Console.WriteLine($"monitor controller received. {data}");

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                new
                {
                    Message = "APIからの通知",
                    ReceivedAt = DateTimeOffset.Now,
                    Data = data,
                }
            );

            return Ok(new { received = true });
        }
    }
}
