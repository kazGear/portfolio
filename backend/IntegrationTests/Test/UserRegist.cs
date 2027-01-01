using CSLib.Database;
using WebApi.Private.Contracts;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace IntegrationTests
{
    public sealed class UserRegist(IntegrationTestFixture fixture)
    {
        [Fact(DisplayName = "パスワードが暗号化されてユーザ登録されること")]
        public async Task UserRegist01()
        {
            var loginId = "userRegist01";
            var registUser = new UserRegistReq(
                loginId: loginId,
                password: "1234",
                dispName: "userRegist01",
                dispShortName: "userRegist01"
                );
            using var client = fixture.CreateApiClient();
            using var response = await client.PutAsJsonAsync(
                "api/user/userRegist",
                registUser,
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            using (var connection = fixture.CreateDatabase())
            {
                IDatabase db = connection;
                const string sql = """
                    SELECT password
                    FROM m_user
                    WHERE login_id = @loginId
                """;
                var storedPassword = await db.Select<string>(sql, new { loginId = loginId });

                Assert.NotEqual(storedPassword.First(), registUser.password);
            }
        }
    }
}
