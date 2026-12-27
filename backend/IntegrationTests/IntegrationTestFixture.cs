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

namespace IntegrationTests;

public sealed class IntegrationTestFixture : IAsyncLifetime
{
    private const string DatabaseName = "kaz_app_test";

    private string? _databaseConnectionString;
    private NpgsqlConnection? _executionLockConnection;
    private WebApplicationFactory<Program>? _application;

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

    public NpgsqlConnection CreateDatabaseConnection()
        => new(_databaseConnectionString
            ?? throw new InvalidOperationException("結合テスト用DBの初期化が必要です。"));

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
            if (_executionLockConnection is not null)
            {
                await _executionLockConnection.DisposeAsync();
                _executionLockConnection = null;
            }
        }
    }

    private async Task ResetTestData()
    {
        // 別のテスト実行からの初期化を防ぎ、接続を閉じるとロックを解放する。
        var connection = new NpgsqlConnectionStringBuilder(_databaseConnectionString)
        {
            Pooling = false
        };
        var db = new NpgsqlConnection(connection.ConnectionString);
        _executionLockConnection = db;
        await db.OpenAsync();

        const string lockSql = "SELECT pg_try_advisory_lock(541287001, 1);";
        await using var lockCommand = new NpgsqlCommand(lockSql, db);
        if (await lockCommand.ExecuteScalarAsync() is not true)
        {
            throw new InvalidOperationException("同じ専用DBで別の結合テストが実行中です。");
        }

        // 結合テストが書き込むテーブルだけを実行開始時に初期化する。
        const string truncateSql = "TRUNCATE TABLE public.m_code;";
        await using var truncateCommand = new NpgsqlCommand(truncateSql, db);
        await truncateCommand.ExecuteNonQueryAsync();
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
