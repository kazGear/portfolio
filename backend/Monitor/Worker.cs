using System.Net.Http.Json;

namespace SystemMonitor
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000")
            };


            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                
                int data = new Random().Next(10000);
                try
                {
                    var response = await client.PostAsJsonAsync(
                        "/api/monitor",
                        data
                    );
                    Console.WriteLine($"送信結果: {(int)response.StatusCode}, 送信データ: {data}");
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
