using CSLib.Database;
using System.Net;
using System.Text.Json;
using Xunit;

namespace IntegrationTests;

public sealed class Sample(IntegrationTestFixture fixture)
{
    [Fact(DisplayName = "属性コード取得APIがPostgreSQLから属性コードだけを返す")]
    public async Task FetchElementCode01()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using (var connection = fixture.CreateDatabase())
        {
            IDatabase db = connection;
            const string sql = """
                INSERT INTO public.m_code (code_id, value, name)
                VALUES ('battle_elements', 99, '結合テスト用属性'),
                       ('test_other', 99, '対象外のコード');
                """;
            await db.Execute(sql);
        }

        using var client = fixture.CreateApiClient();
        using var response =
            await client.GetAsync("/api/common/FetchElementCode", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await using var content = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var body =
            await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);

        var code = Assert.Single(body.RootElement.EnumerateArray());
        Assert.Equal("battle_elements", code.GetProperty("CodeId").GetString());
        Assert.Equal(99, code.GetProperty("Value").GetInt32());
        Assert.Equal("結合テスト用属性", code.GetProperty("Name").GetString());
    }
}
