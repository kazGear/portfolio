using Domain.Users;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace UnitTests.Domain.ValueObjects
{
    public class DisplayShortNameTest
    {
        [Theory(DisplayName = "1文字以上の略称を生成し、前後の空白を除去すること")]
        [InlineData("略", "略")]
        [InlineData(" userRegist01 ", "userRegist01")]
        public void Validation01(string value, string expected)
        {
            var actual = new DisplayShortName(value);

            Assert.Equal(expected, actual.Value);
        }

        [Theory(DisplayName = "空文字の略称は例外になること")]
        [InlineData("")]
        public void Validation02(string value)
        {
            Assert.Throws<ValidationException>(() => new DisplayShortName(value));
        }
    }
}
