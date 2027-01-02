using Domain.Users;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace UnitTests.Domain.ValueObjects
{
    public class DisplayNameTest
    {
        [Theory(DisplayName = "1文字以上の表示名を生成し、前後の空白を除去すること")]
        [InlineData("名", "名")]
        [InlineData(" 表示名 ", "表示名")]
        public void Validation01(string value, string expected)
        {
            var actual = new DisplayName(value);

            Assert.Equal(expected, actual.Value);
        }

        [Theory(DisplayName = "空文字またはnullの表示名は例外になること")]
        [InlineData("")]
        [InlineData(" ")]
        public void Validation02(string value)
        {
            Assert.Throws<ValidationException>(() => new DisplayName(value));
        }
    }
}
