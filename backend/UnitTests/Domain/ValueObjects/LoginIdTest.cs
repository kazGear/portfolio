using Domain.Users;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace UnitTests.Domain.ValueObjects
{
    public class LoginIdTest
    {
        [Theory(DisplayName = "値の検証が通ること")]
        [InlineData("test")]
        [InlineData("TEST")]
        [InlineData("te-_")]
        [InlineData("0189")]
        [InlineData("digit-100-000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001")]
        public void Validation01(string test)
        {
            var loginId = new LoginId(test);
            Assert.Equal(test, loginId.Value);
        }

        [Theory(DisplayName = "値の検証が通らないこと")]
        [InlineData("tes")]
        [InlineData(" tes")]
        [InlineData("tes t")]
        [InlineData(" test")]
        [InlineData("digit-101-0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001")]
        [InlineData("")]
        [InlineData("漢字ID")]
        [InlineData("テストユーザ")]
        [InlineData("test#")]
        [InlineData("test@")]
        [InlineData("test\n")]
        public void Validation02(string test)
        {
            Assert.ThrowsAny<ValidationException>(() => new LoginId(test));
        }
    }
}
