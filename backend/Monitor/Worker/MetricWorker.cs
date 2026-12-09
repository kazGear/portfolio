using Monitor.Domain;
using System.Net.Http.Json;

namespace Monitor.Worker
{
    public class MetricWorker : BackgroundService
    {
        private readonly ILogger<MetricWorker> _logger;
        private readonly IConfiguration _configuration;

        public MetricWorker(ILogger<MetricWorker> logger, IConfiguration configuration)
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

                var metric = new Metric()
                {
                    MetricName = "TmpMetricName",
                };

                try
                {
                    var response = await client.PostAsJsonAsync(
                        "/api/monitor/metric",
                        metric
                    );
                    Console.WriteLine($"送信結果: {(int)response.StatusCode}, 送信データ: {metric.MetricName}");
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
