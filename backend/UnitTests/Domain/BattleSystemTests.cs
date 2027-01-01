using WebApi.Private.Battles;
using Domain.Battles;
using WebApi.Private.Contracts;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain;

public class BattleSystemTests
{
    [Fact(DisplayName = "戦闘不能のモンスターを選択対象から除外すること")]
    public void SelectOneEnemy01()
    {
        var alive = TestMonsters.Create();
        var system = new BattleSystem(new ScenarioRandoms(rolls: [0]));

        Assert.Same(alive, system.SelectOneEnemy([TestMonsters.Create(hp: 0), alive]));
    }

    [Fact(DisplayName = "同じモンスターを引いたら選び直すこと")]
    public void MonsterSelector01()
    {
        var system = new BattleSystem(new ScenarioRandoms(rolls: [2, 2, 0]));

        Assert.Equal(["c", "a"], system.MonsterSelector(new[] { "a", "b", "c" }, 2));
    }

    [Theory(DisplayName = "候補数が足りない場合は例外になること")]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    public void MonsterSelector02(int count, int requested)
    {
        var system = new BattleSystem(new ScenarioRandoms());

        Assert.Throws<Exception>(
            () => system.MonsterSelector(Enumerable.Range(0, count), requested));
    }

    [Fact(DisplayName = "戦闘不能者を除外して補正後の速度の降順に並べること")]
    public void ActionOrder01()
    {
        var first = TestMonsters.Create();
        first.SetSpeed(20);
        var second = TestMonsters.Create();
        var defeated = TestMonsters.Create(hp: 0);
        var system = new BattleSystem(new ScenarioRandoms(adjust: speed => 30 - speed));

        Assert.Equal([second, first], system.ActionOrder([first, defeated, second]));
    }

    [Theory(DisplayName = "乱数が解除率を下回った場合に状態を解除すること")]
    [InlineData(0.49, 0.5, true)]
    [InlineData(0.5, 0.5, false)]
    [InlineData(0.51, 0.5, false)]
    [InlineData(0, 0, false)]
    public void StateIsDisabled01(
        double roll, double cancelRate, bool expected)
    {
        var system = new BattleSystem(new ScenarioRandoms(rates: [roll]));

        Assert.Equal(expected, system.StateIsDisabled(TestStatus.CreatePoison(cancelRate)));
    }

    [Fact(DisplayName = "最高スコアを補正し、配当倍率を小数第2位に丸めること")]
    public void CalcBetRate01()
    {
        var top = new MonsterDto { BetScore = 10 };
        var middle = new MonsterDto { BetScore = 7 };
        var last = new MonsterDto { BetScore = 3 };

        BattleModelMapper.SetBetRates([top, middle, last]);

        Assert.Equal(2.3, top.BetRate);
        Assert.Equal(2.86, middle.BetRate);
        Assert.Equal(6.67, last.BetRate);
    }
}
