using Monitor.Collector;
using Monitor.Domain;
using System.Net.Http.Json;

namespace Monitor.Worker
{
    public class MetricWorker : BackgroundService
    {
        private readonly ILogger<MetricWorker> _logger;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly IEnumerable<IMetricCollector> _collectors;

        public MetricWorker(
            ILogger<MetricWorker> logger,
            IConfiguration configuration,
            IEnumerable<IMetricCollector> collectors
            )
        {
            _logger = logger;
            _configuration = configuration;
            _collectors = collectors;

            var baseUrl = _configuration["ApiSettings:BaseUrl"]
                ?? throw new InvalidOperationException("ApiSettings:BaseUrl is not configured.");

            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        public override void Dispose()
        {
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
                var metrics = await CollectMetrics();

                // TODO Ç†Ç∆Ç≈è¡Ç∑
                foreach (var metric in metrics)
                {
                    Console.WriteLine(metric);
                }

                try
                {
                    var response = await _httpClient.PostAsJsonAsync(
                        "/api/monitor/metric", metrics
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ëóêMé∏îs: {ex.Message}");
                }
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task<IList<Metric>> CollectMetrics()
        {
            var metrics = new List<Metric>();

            foreach (IMetricCollector collector in _collectors)
            {
                metrics.AddRange(await collector.CollectAsync());
            }
            return metrics;
        }
    }
}
