using Monitor.Collector;
using Monitor.Domain;
using System.Diagnostics;
using System.Net.Http.Json;

namespace Monitor.Worker
{
    public class MetricWorker : BackgroundService
    {
        private static readonly TimeSpan CollectionInterval = TimeSpan.FromSeconds(1);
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
                var startedAt = Stopwatch.GetTimestamp();
                var metrics = await CollectMetrics();

                try
                {
                    var response = await _httpClient.PostAsJsonAsync(
                        "/api/monitor/metric", metrics
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"‘—MŽ¸”s: {ex.Message}");
                }

                // ˆ—‚ª‘‚­I‚í‚Á‚Ä‚¢‚ê‚Î‘Ò‚Â
                var remaining = CollectionInterval - Stopwatch.GetElapsedTime(startedAt);
                if (remaining > TimeSpan.Zero)
                {
                    await Task.Delay(remaining, stoppingToken);
                }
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
