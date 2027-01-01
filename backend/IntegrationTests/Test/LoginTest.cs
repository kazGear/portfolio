using WebApi.Private.Contracts;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace IntegrationTests
{
    public class LoginTest(IntegrationTestFixture fixture)
    {
        [Fact(DisplayName = "ログイン処理が成功すること")]
        public async Task Login01()
        {
            var cancellationToken = TestContext.Current.CancellationToken;

            using (var connection = fixture.CreateDatabase())
            {
                // テストユーザ登録
                var registUser = new UserRegistReq(
                    loginId: "login-test01",
                    password: "login-test01",
                    dispName: "login-test01",
                    dispShortName: "login-test01"
                    );
                using var client = fixture.CreateApiClient();
                using var registResponse = await client.PutAsJsonAsync(
                    "api/user/userRegist",
                    registUser,
                    cancellationToken);

                Assert.Equal(HttpStatusCode.Created, registResponse.StatusCode);

                // ログイン実行
                var loginUser = new LoginReq(
                    loginId: "login-test01",
                    password: "login-test01"
                    );
                using var loginResponse = await client.PostAsJsonAsync(
                    "api/auth/login",
                    loginUser,
                    cancellationToken);

                Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

                using var content = await loginResponse.Content.ReadAsStreamAsync(cancellationToken);
                using var body = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);

                Assert.NotNull(body);
            }
        }

        [Fact(DisplayName = "ログイン処理が失敗すること")]
        public async Task Login02()
        {
            var cancellationToken = TestContext.Current.CancellationToken;

            using (var connection = fixture.CreateDatabase())
            {
                // テストユーザ登録
                var registUser = new UserRegistReq(
                    loginId: "login-test02",
                    password: "login-test02",
                    dispName: "login-test02",
                    dispShortName: "login-test02"
                    );
                using var client = fixture.CreateApiClient();
                using var registResponse = await client.PutAsJsonAsync(
                    "api/user/userRegist",
                    registUser,
                    cancellationToken);

                Assert.Equal(HttpStatusCode.Created, registResponse.StatusCode);

                // ログイン実行
                var loginUser = new LoginReq(
                    loginId: "login-test02",
                    password: "login-test22"
                    );
                using var loginResponse = await client.PostAsJsonAsync(
                    "api/auth/login",
                    loginUser,
                    cancellationToken);

                Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);

                using var content = await loginResponse.Content.ReadAsStreamAsync(cancellationToken);
                await Assert.ThrowsAnyAsync<JsonException>(async () => {
                    // 内容が空なら例外になる
                    using var body = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);
                });
            }
        }
    }
}
