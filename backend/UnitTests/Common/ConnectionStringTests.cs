using CSLib.Database;
using Npgsql;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Common;

[CollectionDefinition(nameof(ProcessEnvironment), DisableParallelization = true)]
public class ProcessEnvironment;

[Collection(nameof(ProcessEnvironment))]
public class ConnectionStringTests
{
    private const string ContainerVariable = "DOTNET_RUNNING_IN_CONTAINER";

    [Fact(DisplayName = "コンテナ外では設定済みの接続文字列を使うこと")]
    public void Get01()
    {
        const string expected = "Host=local.test;Database=local";
        InEnvironment(null, () =>
        {
            var configuration = TestConfiguration.Create(
                ("ConnectionStrings:DefaultConnection", expected), ("DB_HOST", "container.test"));

            Assert.Equal(expected, ConnectionString.Get(configuration));
        });
    }

    [Fact(DisplayName = "コンテナ外で接続文字列が未設定なら例外になること")]
    public void Get02()
    {
        InEnvironment(null, () => Assert.Throws<InvalidOperationException>(
            () => ConnectionString.Get(TestConfiguration.Create())));
    }

    [Fact(DisplayName = "コンテナでは設定値から接続文字列を組み立てること")]
    public void Get03()
    {
        InEnvironment("true", () =>
        {
            var configuration = TestConfiguration.Create(
                ("ConnectionStrings:DefaultConnection", "Host=unused.test"),
                ("DB_HOST", "db.test"), ("DB_PORT", "5433"), ("DB_USER", "test_user"),
                ("DB_PASSWORD", "test;value"), ("DB_NAME", "test_db"));
            var result = new NpgsqlConnectionStringBuilder(ConnectionString.Get(configuration));

            Assert.Equal(("db.test", 5433, "test_user", "test;value", "test_db"),
                (result.Host, result.Port, result.Username, result.Password, result.Database));
        });
    }

    [Theory(DisplayName = "コンテナで不足している設定名を例外に含めること")]
    [InlineData("DB_HOST")]
    [InlineData("DB_PORT")]
    [InlineData("DB_USER")]
    [InlineData("DB_PASSWORD")]
    [InlineData("DB_NAME")]
    public void Get04(string setting)
    {
        InEnvironment("true", () =>
        {
            var configuration = TestConfiguration.Create(
                ("DB_HOST", "db.test"), ("DB_PORT", "5432"), ("DB_USER", "user"),
                ("DB_PASSWORD", "test"), ("DB_NAME", "database"));
            configuration[setting] = null;

            var error = Assert.Throws<InvalidOperationException>(
                () => ConnectionString.Get(configuration));
            Assert.Contains(setting, error.Message);
        });
    }

    private static void InEnvironment(string? value, Action test)
    {
        var previous = Environment.GetEnvironmentVariable(ContainerVariable);
        try
        {
            Environment.SetEnvironmentVariable(ContainerVariable, value);
            test();
        }
        finally
        {
            Environment.SetEnvironmentVariable(ContainerVariable, previous);
        }
    }
}
