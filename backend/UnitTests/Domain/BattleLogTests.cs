using Domain.Battle.Log;
using PrivateApi.Common._Log;
using PrivateApi.Domain.DTO;
using System.Text.Json;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain;

public class BattleLogTests
{
    [Fact(DisplayName = "戦闘ログを従来のJSON項目名と値で返すこと")]
    public void Serialize01()
    {
        var entry = new BattleMetaData("target", 50, -10, "skill", 500, true, "回避");
        var response = new BattleLogDTO(entry);

        using JsonDocument json = JsonSerializer.SerializeToDocument(response);
        JsonElement log = json.RootElement;

        Assert.Equal(
            ["TargetMonsterId", "BeforeHp", "ImpactPoint", "StateName", "EnableState",
             "DisableState", "SkillId", "EffectTime", "Message", "IsStop", "IsDodge",
             "AllLoser", "ExistWinner", "WinnerMonsterId", "WinnerMonsterName"],
            log.EnumerateObject().Select(property => property.Name).ToArray());
        Assert.Equal("target", log.GetProperty("TargetMonsterId").GetString());
        Assert.Equal("skill", log.GetProperty("SkillId").GetString());
        Assert.Equal(50, log.GetProperty("BeforeHp").GetInt32());
        Assert.Equal(-10, log.GetProperty("ImpactPoint").GetInt32());
        Assert.Equal(500, log.GetProperty("EffectTime").GetInt32());
        Assert.Equal("回避", log.GetProperty("Message").GetString());
        Assert.True(log.GetProperty("IsDodge").GetBoolean());
    }

    [Fact(DisplayName = "前回取得後の差分を返しつつ全履歴を保持すること")]
    public void DumpMemory01()
    {
        var logger = new BattleLogger();
        var first = new BattleMetaData("first");
        var second = new BattleMetaData("second");
        var third = new BattleMetaData("third");
        logger.Logging(first);
        logger.Logging(second);

        Assert.Equal([first, second], logger.DumpMemory());
        Assert.Empty(logger.DumpMemory());

        logger.Logging(third);
        Assert.Same(third, Assert.Single(logger.DumpMemory()));
        Assert.Equal([first, second, third], logger.DumpAll());
    }

    [Theory(DisplayName = "生存者が0体または1体の場合に戦闘結果を記録すること")]
    [InlineData(0, false, true, "")]
    [InlineData(1, true, false, "first")]
    public void BattleResult01(
        int firstHp, bool winner, bool allLose, string winnerId)
    {
        var logger = new BattleLogger();

        MessageInfo.BattleResult([TestMonsters.Create(hp: firstHp, monsterId: "first"),
            TestMonsters.Create(hp: 0, monsterId: "second")], logger);

        var result = Assert.Single(logger.DumpAll(), item => item.ExistWinner || item.AllLoser);
        Assert.Equal((winner, allLose, winnerId),
            (result.ExistWinner, result.AllLoser, result.WinnerMonsterId));
    }

    [Fact(DisplayName = "生存者が複数いる間は戦闘結果を記録しないこと")]
    public void BattleResult02()
    {
        var logger = new BattleLogger();

        MessageInfo.BattleResult([TestMonsters.Create(), TestMonsters.Create()], logger);

        Assert.Empty(logger.DumpAll());
    }
}
