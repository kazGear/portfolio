using Repository.Common;
using WebApi.Private.Battles;
using CSLib.Const;
using WebApi.Private.Common.Logs;
using Domain.Battles.Factories;
using Domain.Battles.Status;
using WebApi.Private.Contracts;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain;

public class StateTests
{
    public static TheoryData<int, Type> StateTypes => new()
    {
        { CStateType.NONE.Value, typeof(None) },
        { CStateType.POISON.Value, typeof(Poison) },
        { CStateType.SLEEP.Value, typeof(Sleep) },
        { CStateType.CHARM.Value, typeof(Charm) },
        { CStateType.SLOW.Value, typeof(Slow) },
        { CStateType.POWERUP.Value, typeof(PowerUp) },
        { CStateType.DODGEUP.Value, typeof(DodgeUp) },
        { CStateType.CRITICALUP.Value, typeof(CriticalUp) },
        { CStateType.AUTOHEAL.Value, typeof(AutoHeal) },
        { CStateType.DEADLY_POISON.Value, typeof(DeadlyPoison) }
    };

    [Theory(DisplayName = "状態の生成・DTO復元・コピーで型と状態情報を確認すること")]
    [MemberData(nameof(StateTypes))]
    public void Create01(int code, Type type)
    {
        var master = new CodeRow { Value = code, Name = "状態", ShortName = "状", Param3 = 0.25 };
        var factory = new StateFactory([master.ToStatusCode()], new FixedRandoms());
        var state = factory.Create(code);
        var startsActive = type == typeof(Poison) || type == typeof(DeadlyPoison)
            || type == typeof(Sleep) || type == typeof(Charm) || type == typeof(Slow);
        Assert.IsType(type, state);
        Assert.Equal(startsActive, state.Activate);
        state.Activation();

        var dto = new StateDto(state);
        var restored = factory.Create(code, dto.ToDefinition());
        var copy = state.DeepCopy();
        dto.Activate = false;

        AssertState(state, code, master.Name, master.ShortName, master.Param3);
        Assert.IsType(type, restored);
        AssertState(restored, code, master.Name, master.ShortName, master.Param3);
        Assert.True(restored.Activate);
        Assert.Equal(startsActive, factory.Create(code, dto.ToDefinition()).Activate);
        Assert.IsType(type, copy);
        Assert.NotSame(state, copy);
        AssertState(copy, code, master.Name, master.ShortName, master.Param3);
        Assert.Equal(startsActive, copy.Activate);
    }

    [Theory(DisplayName = "解除時に対象IDと解除した状態をログに記録すること")]
    [MemberData(nameof(StateTypes))]
    public void DisabledLogging01(int code, Type type)
    {
        var state = CreateState(code);
        var actor = TestMonsters.Create();
        var logger = new BattleLogger();

        if (type == typeof(None))
        {
            Assert.Throws<NotImplementedException>(() => state.DisabledLogging(actor, logger));
            Assert.Empty(logger.DumpAll());
            return;
        }

        state.DisabledLogging(actor, logger);

        var entry = Assert.Single(logger.DumpAll());
        Assert.Equal(actor.MonsterId, entry.TargetMonsterId);
        Assert.Equal(state.ShortName, entry.StateName);
        Assert.True(entry.DisableState);
    }

    [Fact(DisplayName = "通常状態の効果処理は例外になり、モンスターとログは変化しないこと")]
    public void Impact01()
    {
        var state = TestStatus.CreateNone();
        var actor = TestMonsters.Create(states: [state]);
        var logger = new BattleLogger();

        Assert.Throws<NotImplementedException>(() => state.Impact(actor, logger));

        Assert.Equal(100, actor.Hp);
        Assert.Same(state, Assert.Single(actor.CurrentStatus()));
        Assert.Empty(logger.DumpAll());
    }

    [Theory(DisplayName = "毒と猛毒は最大HPを基準にダメージを与え、対象を記録すること")]
    [InlineData(1, 10)]
    [InlineData(9, 25)]
    public void Impact02(int code, int damage)
    {
        var state = CreateState(code);
        var actor = TestMonsters.Create(hp: 60, maxHp: 100, monsterId: "poisoned");
        var logger = new BattleLogger();

        state.Impact(actor, logger);

        Assert.Equal(60 - damage, actor.Hp);
        var entry = Assert.Single(logger.DumpAll(), item => item.ImpactPoint == damage);
        Assert.Equal("poisoned", entry.TargetMonsterId);
    }

    [Fact(DisplayName = "睡眠中のモンスターをログの対象として記録すること")]
    public void Impact03()
    {
        var actor = TestMonsters.Create(monsterId: "sleeper");
        var logger = new BattleLogger();

        CreateState(CStateType.SLEEP.Value).Impact(actor, logger);

        var entry = Assert.Single(logger.DumpAll());
        Assert.Equal("sleeper", entry.TargetMonsterId);
        Assert.Contains("眠", entry.Message);
    }

    [Theory(DisplayName = "睡眠中を除き、魅了されたモンスターは自身にスキルを使うこと")]
    [InlineData(false)]
    [InlineData(true)]
    public void Impact04(bool sleeping)
    {
        var skill = TestSkills.CreateTestSkill();
        var actor = TestMonsters.Create(skills: [skill],
            states: sleeping ? [CreateState(CStateType.SLEEP.Value)] : []);
        var logger = new BattleLogger();

        CreateState(CStateType.CHARM.Value).Impact(actor, logger);

        if (sleeping)
        {
            Assert.Equal(0, skill.UseCount);
            Assert.Empty(logger.DumpAll());
            return;
        }

        Assert.Equal(1, skill.UseCount);
        Assert.Same(actor, skill.Actor);
        Assert.Same(actor, Assert.Single(skill.Targets));
    }

    [Theory(DisplayName = "能力変化は重複せず、解除時は初期値に戻ること")]
    [InlineData(4, 2)]
    [InlineData(5, 17)]
    [InlineData(6, 0.5)]
    public void Impact05(int code, double expected)
    {
        var state = CreateState(code);
        var actor = TestMonsters.Create(dodge: 0.25);
        var logger = new BattleLogger();
        double ReadAttribute() => state switch
        {
            Slow => actor.Speed,
            PowerUp => actor.Attack,
            _ => actor.Dodge
        };
        var original = ReadAttribute();

        state.Impact(actor, logger);
        Assert.Equal(expected, ReadAttribute());
        state.Impact(actor, logger);
        Assert.Equal(expected, ReadAttribute());

        state.DisabledLogging(actor, logger);
        Assert.Equal(original, ReadAttribute());
    }

    [Fact(DisplayName = "各スキルのクリティカル率に一度だけ補正を適用し、解除時に戻すこと")]
    public void Impact06()
    {
        var first = TestSkills.CreateDamage(critical: 0.125);
        var second = TestSkills.CreateDamage(critical: 0.25);
        var actor = TestMonsters.Create(skills: [first, second]);
        var state = CreateState(CStateType.CRITICALUP.Value);
        var logger = new BattleLogger();

        state.Impact(actor, logger);
        Assert.Equal((0.5, 1), (first.Critical, second.Critical));
        state.Impact(actor, logger);
        Assert.Equal((0.5, 1), (first.Critical, second.Critical));

        state.DisabledLogging(actor, logger);
        Assert.Equal((0.125, 0.25), (first.Critical, second.Critical));
    }

    [Theory(DisplayName = "最大HPを基準に回復し、最大HPを超えないこと")]
    [InlineData(40, 55)]
    [InlineData(95, 100)]
    [InlineData(100, 100)]
    public void Impact07(int hp, int expected)
    {
        var actor = TestMonsters.Create(hp: hp, maxHp: 100);
        var logger = new BattleLogger();

        CreateState(CStateType.AUTOHEAL.Value).Impact(actor, logger);

        Assert.Equal(expected, actor.Hp);
        Assert.All(logger.DumpAll(), entry => Assert.Equal(actor.MonsterId, entry.TargetMonsterId));
    }

    private static IState CreateState(int code)
    {
        var master = new CodeRow { Value = code, Name = "状態", ShortName = "状", Param3 = 0.25 };
        return new StateFactory([master.ToStatusCode()], new FixedRandoms()).Create(code);
    }

    private static void AssertState(
        IState state, int code, string name, string shortName, double cancelRate)
    {
        Assert.Equal(code, state.StateType);
        Assert.Equal(name, state.Name);
        Assert.Equal(shortName, state.ShortName);
        Assert.Equal(cancelRate, state.CancelRate);
    }
}
