using Monitor.Collector;
using Monitor.Domain;
using PerformanceStatistics;
using System.Net.Http.Json;

namespace Monitor.Worker
{
    public class MetricWorker : BackgroundService
    {
        private readonly ILogger<MetricWorker> _logger;
        private readonly IConfiguration _configuration;
        private readonly IPerformanceStatistics _stats;
        private readonly HttpClient _httpClient;

        public MetricWorker(ILogger<MetricWorker> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            _stats = PerformanceStatisticsFactory.Create();
            
            var baseUrl = _configuration["ApiSettings:BaseUrl"]
                ?? throw new InvalidOperationException("ApiSettings:BaseUrl is not configured.");

            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl)};
        }

        public override void Dispose()
        {
            _stats.Dispose();
            _httpClient.Dispose();
            base.Dispose();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker started at: {time}", DateTimeOffset.Now);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var response = await _httpClient.PostAsJsonAsync(
                        "/api/monitor/metric",
                        CollectOsMetrics()
                    );
                    Console.WriteLine($"ëóêMåãâ : {(int)response.StatusCode}, Metric Worker");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ëóêMé∏îs: {ex.Message}");
                }
                await Task.Delay(1000, stoppingToken);
            }
        }

        private IList<SystemMetric> CollectOsMetrics()
        {
            return [
                new Cpu(_stats).CollectUsage(),

                new Memory(_stats).CollectUsage(),
                new Memory(_stats).CollectTotal(),

                new Disk(_stats).CollectUsage(),
                new Disk(_stats).CollectTotal(),

                new Swap(_stats).CollectTotal(),

                new Network(_stats).CollectNetworkReceived(),
                new Network(_stats).CollectNetworkSent(),
            ];
        }
    }
}
