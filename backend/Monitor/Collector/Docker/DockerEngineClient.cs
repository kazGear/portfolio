using System.IO.Pipes;
using System.Net.Http.Json;
using System.Net.Sockets;

namespace Monitor.Collector.Docker
{
    /// <summary>
    /// Docker Engine API へ HTTP リクエストを送り、応答を受け取る窓口。
    /// コンテナの状態を判断したり Metric を作ったりするのは、このクラスの役割ではない。
    /// </summary>
    internal class DockerEngineClient : IDisposable
    {
        private readonly HttpClient _httpClient;

        public DockerEngineClient(IConfiguration configuration)
        {
            // 接続先は環境設定から読み取ります。
            // Linux の unix://、Windows の npipe://、通常の HTTP URL に対応。
            var endpoint = configuration["Monitor:Docker:Endpoint"]
                ?? throw new InvalidOperationException("Monitor:Docker:Endpoint is not configured.");

            if (endpoint.StartsWith("unix://"))
            {
                // Linux: Docker Engine が待ち受ける Unix ドメインソケットに接続。
                // localhost は HTTP の宛先表現として使い、実際の接続先は下の ConnectCallback で指定する。
                _httpClient = new HttpClient(UnixSocketHandler(endpoint["unix://".Length..]))
                {
                    BaseAddress = new Uri("http://localhost"),
                };
                return;
            }

            if (endpoint.StartsWith("npipe://./pipe/"))
            {
                // Windows: Docker Engine が待ち受ける名前付きパイプに接続。
                // ここでも localhost は HTTP の宛先表現で、実際の接続は下の ConnectCallback が行なう。
                _httpClient = new HttpClient(NamedPipeHandler(endpoint["npipe://./pipe/".Length..]))
                {
                    BaseAddress = new Uri("http://localhost"),
                };
                return;
            }

            _httpClient = new HttpClient { BaseAddress = new Uri(endpoint) };
        }

        private SocketsHttpHandler UnixSocketHandler(string socketPath)
        {
            return new SocketsHttpHandler
            {
                // 指定された Unix ソケットへつなぎ、その通信路を HTTP の送受信に渡す。
                ConnectCallback = async (_, cancellationToken) =>
                {
                    var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                    await socket.ConnectAsync(new UnixDomainSocketEndPoint(socketPath), cancellationToken);

                    return new NetworkStream(socket, true);
                },
            };
        }

        private SocketsHttpHandler NamedPipeHandler(string pipeName)
        {
            return new SocketsHttpHandler
            {
                // Windows の名前付きパイプへつなぎ、その通信路を HTTP の送受信に渡す。
                ConnectCallback = async (_, cancellationToken) =>
                {
                    var pipe = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
                    await pipe.ConnectAsync(cancellationToken);

                    return pipe;
                },
            };
        }

        internal async Task<IList<DockerContainerDto>> GetContainersAsync()
        {
            return await _httpClient.GetFromJsonAsync<IList<DockerContainerDto>>("/containers/json") ?? [];
        }

        internal async Task<ContainerStatsDto> GetStatsAsync(string containerId)
        {
            // 指定コンテナの stats を一度だけ取得（継続的なストリームにはしない）。
            return await _httpClient.GetFromJsonAsync<ContainerStatsDto>(
                $"/containers/{Uri.EscapeDataString(containerId)}/stats?stream=false&one-shot=true")
                    ?? throw new InvalidOperationException($"Docker stats response was empty for {containerId}.");
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}
