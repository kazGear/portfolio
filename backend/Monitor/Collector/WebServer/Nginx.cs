using Monitor.Domain;

namespace Monitor.Collector.WebServer
{
    internal class Nginx : IMetricCollector
    {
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
                Console.WriteLine($"get async to {_statusUrl}");
                using var response = await _httpClient.GetAsync(_statusUrl);
                //response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"nginx success !! {response.StatusCode}\n{response.ToString()}\n");
                Console.WriteLine($"response content :\n{content}\n");
            } catch (Exception e)
            {
                Console.WriteLine($"nginx error. {e.ToString()}");
            }

            return [];
        }
        private IEnumerable<Metric> ParseStatus(string response)
        {
            var tmp = """
            nginx success !! OK
            monitor-1  | StatusCode: 200, ReasonPhrase: 'OK', Version: 1.1, Content: System.Net.Http.HttpConnectionResponseContent, Headers:
            monitor-1  | {
            monitor-1  |   Server: nginx/1.25.5
            monitor-1  |   Date: Fri, 11 Dec 2026 12:38:29 GMT
            monitor-1  |   Connection: keep-alive
            monitor-1  |   Content-Type: text/plain
            monitor-1  |   Content-Length: 99
            monitor-1  | }
            monitor-1  | 
            monitor-1  | response content :
            monitor-1  | Active connections: 1 
            monitor-1  | server accepts handled requests
            monitor-1  |  2 2 589 
            monitor-1  | Reading: 0 Writing: 1 Waiting: 0 
            """;
            var lines = response.Split(
                '\n',
                StringSplitOptions.RemoveEmptyEntries);

            var connections = int.Parse(
                lines[0].Split(':')[1].Trim());

            var requests = lines[2].Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            var states = lines[3].Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            var accepts = long.Parse(requests[0]);
            var handled = long.Parse(requests[1]);
            var totalRequests = long.Parse(requests[2]);

            var reading = int.Parse(states[1]);
            var writing = int.Parse(states[3]);
            var waiting = int.Parse(states[5]);

            // ここで既存のSystemMetricに変換する
            // Category: nginx
            // MetricName: active_connections など

            return [];
        }
    }
}
