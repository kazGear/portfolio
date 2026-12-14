using Monitor.Domain;

namespace Monitor.Collector.WebServer
{
    internal class Nginx : IMetricCollector
    {
        /*
         * 取得できるレスポンスサンプル
         * monitor-1  | response content :
         * monitor-1  | Active connections: 1 
         * monitor-1  | server accepts handled requests
         * monitor-1  |  2 2 589 （左から 受け付けた接続数、処理した接続数、処理したリクエスト数）
         * monitor-1  | Reading: 0 Writing: 1 Waiting: 0
         */

        private readonly HttpClient _httpClient;
        private readonly string _statusUrl;

        public Nginx(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;

            _statusUrl = configuration["Nginx:StatusUrl"]
                ?? throw new InvalidOperationException("Nginx:StatusUrl is not configured.");
        }

        public async Task<IList<Metric>> CollectAsync()
        {
            try
            {
                using var response = await _httpClient.GetAsync(_statusUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                return ParseStatus(content).ToList();
            }
            catch (Exception e)
            {
                Console.WriteLine($"nginx error. {e}");
                return [];
            }
        }

        private IEnumerable<Metric> ParseStatus(string response)
        {
            return
            [
                ActiveConnections(response),
                ReadingConnections(response),
                WritingConnections(response),
                WaitingConnections(response),
                AcceptedConnections(response),
                HandledConnections(response),
                Requests(response),
            ];
        }

        private Metric AcceptedConnections(string response)
        {
            var statsLine = response.Split("server accepts handled requests")[1].Split('\n')[1];
            var value = long.Parse(statsLine.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.ACCEPTED_CONNECTIONS,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.COUNT,
            };
        }

        private Metric HandledConnections(string response)
        {
            var statsLine = response.Split("server accepts handled requests")[1].Split('\n')[1];
            var value = long.Parse(statsLine.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.HANDLED_CONNECTIONS,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.COUNT,
            };
        }

        private Metric Requests(string response)
        {
            var statsLine = response.Split("server accepts handled requests")[1].Split('\n')[1];
            var value = long.Parse(statsLine.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.REQUESTS,
                MetricType = MetricType.COUNTER,
                Value = value,
                Unit = Unit.COUNT,
            };
        }
        private Metric ActiveConnections(string response)
        {
            var line = response.Split('\n').First(line => line.Contains("Active connections:"));

            var value = int.Parse(line.Split(':')[1]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.ACTIVE_CONNECTIONS,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.COUNT,
            };
        }

        private Metric ReadingConnections(string response)
        {
            var value = int.Parse(response.Split("Reading:")[1].Trim().Split(' ')[0]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.READING_CONNECTIONS,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.COUNT,
            };
        }

        private Metric WritingConnections(string response)
        {
            var value = int.Parse(response.Split("Writing:")[1].Trim().Split(' ')[0]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.WRITING_CONNECTIONS,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.COUNT,
            };
        }

        private Metric WaitingConnections(string response)
        {
            var value = int.Parse(response.Split("Waiting:")[1].Trim().Split(' ')[0]);

            return new Metric()
            {
                Category = Category.NGINX,
                MetricName = MetricName.WAITING_CONNECTIONS,
                MetricType = MetricType.GAUGE,
                Value = value,
                Unit = Unit.COUNT,
            };
        }
    }
}
