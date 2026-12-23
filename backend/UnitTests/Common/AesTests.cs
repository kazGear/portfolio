using CSLib.Lib;
using Xunit;

namespace UnitTests.Common;

public class AesTests
{
    [Theory(DisplayName = "暗号化したテスト文字列を復号すると元に戻ること")]
    [InlineData("")]
    [InlineData("unit-test")]
    [InlineData("日本語のテスト文字列")]
    public void AesEncrypt01(string input)
    {
        var encrypted = Aes.AesEncrypt(input);

        Assert.NotEmpty(Convert.FromBase64String(encrypted));
        Assert.Equal(input, Aes.AesDecrypt(encrypted));
    }

    [Fact(DisplayName = "暗号化と復号が既存の保存形式と互換であること")]
    public void AesEncrypt02()
    {
        const string input = "synthetic-test-value";
        const string stored = "HDBXJ5/n41p1YqLIsJfjIyqv5P2w5S7Qoa0zTLl9a4s=";

        Assert.Equal(stored, Aes.AesEncrypt(input));
        Assert.Equal(input, Aes.AesDecrypt(stored));
    }
}
