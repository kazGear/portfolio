using CSLib.Lib;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Common;

public class JwtTests
{
    private static readonly string TestKey = new('a', 32);
    private const string Issuer = "unit-test-issuer";
    private const string Audience = "unit-test-audience";

    [Fact(DisplayName = "発行したトークンをJWTライブラリで検証できること")]
    public void GenerateJwtToken01()
    {
        var configuration = TestConfiguration.Create(
            ("Jwt:Key", TestKey), ("Jwt:Issuer", Issuer), ("Jwt:Audience", Audience),
            ("Jwt:ExpireDays", "2"));
        var before = DateTime.UtcNow;

        var token = Jwt.GenerateJwtToken("test-user", configuration);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(token, new TokenValidationParameters
        {
            ValidIssuer = Issuer,
            ValidAudience = Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestKey))
        }, out var validated);

        Assert.Equal("test-user", principal.FindFirst(JwtRegisteredClaimNames.Sid)?.Value);
        Assert.InRange(validated.ValidTo,
            before.AddDays(2).AddSeconds(-1), DateTime.UtcNow.AddDays(2));
        Assert.True(Jwt.IsValidToken(token));
    }

    [Fact(DisplayName = "有効期限切れのトークンにはfalseを返すこと")]
    public void IsValidToken01()
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateEncodedJwt(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            IssuedAt = DateTime.UtcNow.AddDays(-3),
            NotBefore = DateTime.UtcNow.AddDays(-3),
            Expires = DateTime.UtcNow.AddDays(-2),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestKey)),
                SecurityAlgorithms.HmacSha256)
        });

        Assert.False(Jwt.IsValidToken(token));
    }
}
