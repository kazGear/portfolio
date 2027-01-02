using Domain.Users;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace UnitTests.Domain.ValueObjects
{
    public class LoginPasswordTest
    {
        [Theory(DisplayName = "4文字以上のパスワードを生成し、前後の空白を除去すること")]
        [InlineData("1234", "1234")]
        [InlineData(" abc ", "abc")]
        public void Validation01(string value, string expected)
        {
            var actual = new LoginPassword(value);

            Assert.Equal(expected, actual.Value);
        }

        [Theory(DisplayName = "4文字未満のパスワードは例外になること")]
        [InlineData("123")]
        [InlineData("")]
        public void Validation02(string value)
        {
            Assert.Throws<ValidationException>(() => new LoginPassword(value));
        }
    }
}
