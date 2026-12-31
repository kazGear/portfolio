using CSLib.Lib;
using Xunit;

[assembly: CaptureConsole]
namespace UnitTests.Common
{
    public class PasswordTest
    {
        [Theory(DisplayName = "パスワードハッシュ化")]
        [InlineData("1234")]
        [InlineData("AaBbCc-_")]
        [InlineData("ぱすわーど")]
        [InlineData("パスワード")]
        [InlineData("暗号")]
        public void GetHash(string password)
        {
            string hash = Password.GetHash(password);
Console.WriteLine($"pass: {password}, hash: {hash}");
            Assert.NotEqual(password, hash);
            Assert.True(hash.Length > 20);
        }

        [Theory(DisplayName = "パスワードハッシュ突合：入力一致")]
        [InlineData("1234", "1234")]
        [InlineData("AaBbCc-_", "AaBbCc-_")]
        [InlineData("ぱすわーど", "ぱすわーど")]
        [InlineData("パスワード", "パスワード")]
        [InlineData("暗号", "暗号")]
        public void IsValidPassword01(string storedPassword, string inputPassword)
        {
            storedPassword = Password.GetHash(storedPassword);
            bool isValid = Password.IsValid(storedPassword, inputPassword);

            Assert.True(isValid);
        }

        [Theory(DisplayName = "パスワードハッシュ突合：入力不一致")]
        [InlineData("1234", "1235")]
        [InlineData("AaBbCc-_", "aaBbCc-_")]
        [InlineData("ぱすわーど", "ぱすわー")]
        [InlineData("パスワード", "バズワード")]
        [InlineData("暗号", "暗合")]
        public void IsValidPassword02(string storedPassword, string inputPassword)
        {
            storedPassword = Password.GetHash(storedPassword);
            bool isValid = Password.IsValid(storedPassword, inputPassword);

            Assert.False(isValid);
        }

    }
}
