using CSLib.Database;
using CSLib.Notify;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Xunit;

[assembly: AssemblyFixture(typeof(IntegrationTests.IntegrationTestFixture))]
[assembly: CaptureConsole]

namespace IntegrationTests;

public sealed class IntegrationTestFixture : IAsyncLifetime
{
    private const string DatabaseName = "kaz_app_test";

    private string? _databaseConnectionString;
    private PostgreSQL? _executionLockConnection;
    private WebApplicationFactory<Program>? _application;

    private string DatabaseConnectionString => _databaseConnectionString
        ?? throw new InvalidOperationException("結合テスト用DBの初期化が必要です。");

    public async ValueTask InitializeAsync()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<IntegrationTestFixture>()
            .Build();

        var connection = new NpgsqlConnectionStringBuilder(
            configuration.GetConnectionString("IntegrationTests")
            ?? throw new InvalidOperationException("結合テスト用DBのユーザーシークレットが未設定です。"));

        if (connection.Host is not ("127.0.0.1" or "localhost" or "::1") ||
            connection.Database != DatabaseName || connection.Username != DatabaseName)
        {
            throw new InvalidOperationException(
                $"結合テストはローカルの専用DB・ユーザー {DatabaseName} を指定してください。");
        }

        connection.SearchPath = "public";
        _databaseConnectionString = connection.ConnectionString;

        try
        {
            await ResetTestData();

            _application = new ApiFactory(_databaseConnectionString);
            _ = _application.Server;
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    public HttpClient CreateApiClient()
        => (_application ?? throw new InvalidOperationException("apiの初期化が必要です。"))
            .Server.CreateClient();

    public PostgreSQL CreateDatabase() => new(DatabaseConnectionString);

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_application is not null)
            {
                await _application.DisposeAsync();
                _application = null;
            }
        }
        finally
        {
            _executionLockConnection?.Dispose();
            _executionLockConnection = null;
        }
    }

    private async Task ResetTestData()
    {
        // 別のテスト実行からの初期化を防ぎ、接続を閉じるとロックを解放する。
        var connection = new NpgsqlConnectionStringBuilder(DatabaseConnectionString)
        {
            Pooling = false
        };
        _executionLockConnection = new PostgreSQL(connection.ConnectionString);
        _executionLockConnection.ConnectionOpen();

        IDatabase db = _executionLockConnection;
        const string lockSql = "SELECT pg_try_advisory_lock(541287001, 1);";
        var locks = await db.Select<bool>(lockSql);
        if (!locks.Single())
        {
            throw new InvalidOperationException("同じ専用DBで別の結合テストが実行中です。");
        }

        // 結合テストが書き込むテーブルだけを実行開始時に初期化する。
        const string truncateSql = """
            TRUNCATE TABLE public.m_code;
            TRUNCATE TABLE public.m_user;
            TRUNCATE TABLE public.t_my_item;
            TRUNCATE TABLE public.m_available_stores;
            """;
        await db.Execute(truncateSql);
    }

    private sealed class ApiFactory(string connectionString)
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.Sources.Clear();
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = connectionString,
                    ["Jwt:Issuer"] = "integration-tests",
                    ["Jwt:Audience"] = "integration-tests",
                    ["Jwt:Key"] = Guid.NewGuid().ToString("N")
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<INotify>();
                services.AddSingleton<INotify, TestNotify>();
            });
        }
    }

    private sealed class TestNotify : INotify
    {
        public Task NotifyAsync(string message) => Task.CompletedTask;
    }
}
