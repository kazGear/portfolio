using Monitor.Domain;
using System.Net.Http.Json;

namespace Monitor.Worker
{
    public class EventWorker : BackgroundService
    {
        private readonly ILogger<EventWorker> _logger;
        private readonly IConfiguration _configuration;

        public EventWorker(ILogger<EventWorker> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var baseUrl = _configuration["ApiSettings:BaseUrl"]
                ?? throw new InvalidOperationException("ApiSettings:BaseUrl is not configured.");

            using var client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                
                var e = new Event()
                {
                    EventName = "not implement event monitor."
                };

                try
                {
                    var response = await client.PostAsJsonAsync(
                        "/api/monitor/event",
                        e
                    );
                    Console.WriteLine($"送信結果: {(int)response.StatusCode}, 送信データ: {e.EventName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"送信失敗: {ex.Message}");
                }
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
