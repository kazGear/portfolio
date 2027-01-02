using UnitTests.Helper;
using WebApi.Private.Contracts;
using Xunit;

namespace UnitTests.Contracts
{
    public class UserRegistReqTest(DtoValidator validator)
        : IClassFixture<DtoValidator>
    {
        [Theory(DisplayName = "パスワード入力パターン：正常")]
        [InlineData("pass")]
        [InlineData("PASS")]
        [InlineData("-09_")]
        [InlineData("Password-length-100_00000000000000000000000000000000000000000000000000000000000000000000000000000000E")]
        public void UserPassword01(string password)
        {
            var req = new UserRegistReq(
                "loginId", password, "dispName", "short");

            var modelState = validator.Validate(req);

            Assert.True(modelState.IsValid);
        }

        [Theory(DisplayName = "パスワード入力パターン：無効")]
        [InlineData("ぱすわーど")]
        [InlineData("パスワード")]
        [InlineData("暗号登録")]
        [InlineData("pas")]
        [InlineData("pass+")]
        [InlineData("pass@")]
        [InlineData("pass\n")]
        [InlineData(" pass ")]
        public void UserPassword02(string password)
        {
            var req = new UserRegistReq(
                "loginId", password, "dispName", "short");

            var modelState = validator.Validate(req);

            Assert.False(modelState.IsValid);
        }

        [Theory(DisplayName = "省略表示名：正常")]
        [InlineData("disp1")]
        [InlineData("略")]
        [InlineData("略称名０１")]
        public void DispShortName01(string shortName)
        {
            var req = new UserRegistReq(
                "loginId", "password", "dispName", shortName);

            var modelState = validator.Validate(req);

            Assert.True(modelState.IsValid);
        }

        [Theory(DisplayName = "省略表示名：異常")]
        [InlineData("")]
        [InlineData("123456")]
        [InlineData("略称名０１１")]
        public void DispShortName02(string shortName)
        {
            var req = new UserRegistReq(
                "loginId", "password", "dispName", shortName);

            var modelState = validator.Validate(req);

            Assert.False(modelState.IsValid);
        }
    }
}
