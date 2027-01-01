using Repository.Battle;
using WebApi.Private.Battles;
using CSLib.Const;
using WebApi.Private.Common.Logs;
using WebApi.Private.Contracts;
using Domain.Battles;
using Domain.Battles.Skills;
using Domain.Battles.Status;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain;

public class SkillTests
{
    [Theory(DisplayName = "属性が弱点と一致する場合だけダメージを増やすこと")]
    [InlineData(true, true, 18)]
    [InlineData(true, false, 10)]
    [InlineData(false, true, 10)]
    [InlineData(false, false, 10)]
    public void WeeknessDamage01(
        bool hasElement, bool hasWeakness, int expected)
    {
        var element = CElement.FIRE.Value;
        var dto = TestSkills.CreateDto();
        dto.ElementType = hasElement ? element : CElement.NONE.Value;
        var enemy = TestMonsters.Create(weakness: hasWeakness ? element : CElement.NONE.Value);
        var skill = new TestSkill(dto);
        var logger = new BattleLogger();

        Assert.Equal(expected, skill.WeeknessDamage(skill, enemy, 10, logger));
        Assert.Equal(expected == 18, logger.DumpAll().Count == 1);
    }

    [Fact(DisplayName = "異なる属性ではダメージが変わらないこと")]
    public void WeeknessDamage02()
    {
        var dto = TestSkills.CreateDto();
        dto.ElementType = CElement.FIRE.Value;
        var enemy = TestMonsters.Create(weakness: CElement.ICE.Value);
        var skill = new TestSkill(dto);

        Assert.Equal(10, skill.WeeknessDamage(skill, enemy, 10, new BattleLogger()));
    }

    [Theory(DisplayName = "乱数がクリティカル率と一致する場合もクリティカルになること")]
    [InlineData(0.49, 0.5, 18)]
    [InlineData(0.5, 0.5, 18)]
    [InlineData(0.51, 0.5, 10)]
    [InlineData(0, 0, 18)]
    public void CriticalDamage01(double roll, double rate, int expected)
    {
        var skill = TestSkills.CreateDamage(
            critical: rate, randoms: new ScenarioRandoms(rates: [roll]));

        Assert.Equal(expected, skill.CriticalDamage(skill, 10, new BattleLogger()));
    }

    [Theory(DisplayName = "回避率を命中率から引き、乱数が境界値と一致する場合も命中すること")]
    [InlineData(0.49, 0.75, 0.25, true)]
    [InlineData(0.5, 0.75, 0.25, true)]
    [InlineData(0.51, 0.75, 0.25, false)]
    [InlineData(0.51, 0.75, 0, true)]
    [InlineData(0, 0, 0, true)]
    public void IsHitSkill01(
        double roll, double hitRate, double dodge, bool expected)
    {
        var skill = TestSkills.CreateDamage(hitRate: hitRate,
            randoms: new ScenarioRandoms(rates: [roll]));

        Assert.Equal(expected, skill.IsHitSkill(skill, TestMonsters.Create(dodge: dodge)));
    }

    [Fact(DisplayName = "補正率を掛けて端数を切り捨てること")]
    public void PowerDown01()
    {
        var skill = TestSkills.CreateDamage(attack: 31, randoms: new ScenarioRandoms(rates: [0.5]));

        skill.PowerDown();

        Assert.Equal(15, skill.Attack);
    }

    [Fact(DisplayName = "スキルの値をDTOへ引き継ぎ、演出時間はDTOの既定値になること")]
    public void ModelToDTO01()
    {
        var dto = TestSkills.CreateDto();
        dto.DefaultCritical = 0.25;
        dto.Critical = 0.5;
        dto.HitRate = 0.75;
        dto.EffectTime = 300;

        var result = new SkillRow(new TestSkill(dto));

        Assert.Equal(dto.SkillId, result.SkillId);
        Assert.Equal(dto.Attack, result.Attack);
        Assert.Equal(dto.DefaultCritical, result.DefaultCritical);
        Assert.Equal(dto.Critical, result.Critical);
        Assert.Equal(dto.HitRate, result.HitRate);
        Assert.Equal(dto.TargetType, result.TargetType);
        Assert.Equal(1000, result.EffectTime);
    }

    [Theory(DisplayName = "対象種別に応じて攻撃し、全体攻撃の後は威力を戻すこと")]
    [InlineData("single", false, 60, 100)]
    [InlineData("all", false, 75, 75)]
    [InlineData("random", true, 60, 100)]
    [InlineData("random", false, 75, 75)]
    public void Use01(
        string target, bool choice, int firstHp, int secondHp)
    {
        var dto = TestSkills.CreateDto();
        dto.TargetType = TargetCode(target);
        var randoms = new ScenarioRandoms(rolls: [0], rates: [0.5, 0.5, 0.5, 0.5, 0.5],
            choice: choice);
        var skill = new DamageSkill(dto.ToDefinition(), new BattleSystem(randoms), randoms);
        var first = TestMonsters.Create(monsterId: "first");
        var second = TestMonsters.Create(monsterId: "second");
        var defeated = TestMonsters.Create(hp: 0, monsterId: "defeated");
        var logger = new BattleLogger();

        skill.Use([defeated, first, second], TestMonsters.Create(), logger);

        Assert.Equal(firstHp, first.Hp);
        Assert.Equal(secondHp, second.Hp);
        Assert.Equal(30, skill.Attack);
        Assert.DoesNotContain(logger.DumpAll(), entry => entry.TargetMonsterId == "defeated");
    }

    [Fact(DisplayName = "攻撃を回避した場合はHPを減らさず、回避ログを記録すること")]
    public void Use02()
    {
        var dto = TestSkills.CreateDto();
        dto.HitRate = 0.25;
        var randoms = new ScenarioRandoms(rolls: [0], rates: [0.5]);
        var skill = new DamageSkill(dto.ToDefinition(), new BattleSystem(randoms), randoms);
        var enemy = TestMonsters.Create();
        var logger = new BattleLogger();

        skill.Use([enemy], TestMonsters.Create(), logger);

        Assert.Equal(100, enemy.Hp);
        Assert.True(Assert.Single(logger.DumpAll()).IsDodge);
    }

    [Fact(DisplayName = "不正な攻撃対象は例外になること")]
    public void Use03()
    {
        var dto = TestSkills.CreateDto();
        dto.TargetType = -1;
        var randoms = new ScenarioRandoms();
        var skill = new DamageSkill(dto.ToDefinition(), new BattleSystem(randoms), randoms);

        Assert.Throws<Exception>(() => skill.Use([], TestMonsters.Create(), new BattleLogger()));
    }

    [Theory(DisplayName = "自身だけを最大HPまで回復すること")]
    [InlineData(25, 65)]
    [InlineData(80, 100)]
    [InlineData(100, 100)]
    public void Use04(int hp, int expected)
    {
        var actor = TestMonsters.Create(hp: hp, maxHp: 100, monsterId: "actor");
        var enemy = TestMonsters.Create(hp: 50, maxHp: 100, monsterId: "enemy");
        var skill = new HealSkill(TestSkills.CreateDto().ToDefinition(), new FixedRandoms());
        var logger = new BattleLogger();

        skill.Use([enemy], actor, logger);

        Assert.Equal(expected, actor.Hp);
        Assert.Equal(50, enemy.Hp);
        Assert.Equal("actor", Assert.Single(logger.DumpAll()).TargetMonsterId);
    }

    [Fact(DisplayName = "現在HPに対する割合でダメージを計算し、端数を切り捨てること")]
    public void Use05()
    {
        var randoms = new ScenarioRandoms(rolls: [0]);
        var skill = new RateDamageSkill(TestSkills.CreateDto().ToDefinition(), new BattleSystem(randoms), randoms);
        var enemy = TestMonsters.Create(hp: 67, maxHp: 100);
        var logger = new BattleLogger();

        skill.Use([enemy], TestMonsters.Create(), logger);

        Assert.Equal(47, enemy.Hp);
        Assert.Equal(20, Assert.Single(logger.DumpAll()).ImpactPoint);
    }

    [Theory(DisplayName = "残りHPと最低成功率を使って即死を判定すること")]
    [InlineData(100, 0.05, true)]
    [InlineData(100, 0.051, false)]
    [InlineData(50, 0.5, true)]
    [InlineData(50, 0.51, false)]
    public void Use06(int hp, double roll, bool succeeds)
    {
        var randoms = new ScenarioRandoms(rolls: [1], rates: [roll]);
        var skill = new DeadSkill(TestSkills.CreateDto().ToDefinition(), new BattleSystem(randoms), randoms);
        var other = TestMonsters.Create(monsterId: "other");
        var enemy = TestMonsters.Create(hp: hp, maxHp: 100, monsterId: "selected");
        var logger = new BattleLogger();

        skill.Use([other, enemy], TestMonsters.Create(), logger);

        Assert.Equal(100, other.Hp);
        Assert.Equal(succeeds ? 0 : hp, enemy.Hp);
        var entry = Assert.Single(logger.DumpAll());
        Assert.Equal("selected", entry.TargetMonsterId);
        Assert.Equal(succeeds, entry.ImpactPoint > 0);
    }

    [Theory(DisplayName = "対象ごとに命中を判定し、状態を別インスタンスで付与すること")]
    [InlineData(false, 0.25, true, false)]
    [InlineData(false, 0.75, false, false)]
    [InlineData(true, 0.25, true, true)]
    [InlineData(true, 0.75, false, true)]
    public void Use07(
        bool all, double firstRoll, bool firstHit, bool secondHit)
    {
        var dto = TestSkills.CreateDto();
        dto.HitRate = 0.5;
        dto.TargetType = all ? CTarget.ENEMY_ALL.Value : CTarget.ENEMY_RANDOM.Value;
        var randoms = new ScenarioRandoms(rolls: [0], rates: [firstRoll, 0.25]);
        var template = TestStatus.CreatePoison();
        var skill = new StateSkill(dto.ToDefinition(), template, new BattleSystem(randoms), randoms);
        var first = TestMonsters.Create(monsterId: "first");
        var second = TestMonsters.Create(monsterId: "second");
        var logger = new BattleLogger();

        skill.Use([first, second], TestMonsters.Create(), logger);

        var firstState = AssertStateApplication(firstHit, first.CurrentStatus(), template);
        var secondState = AssertStateApplication(secondHit, second.CurrentStatus(), template);
        if (firstHit && secondHit) Assert.NotSame(firstState, secondState);
        Assert.Equal(!firstHit, logger.DumpAll().Any(log => log.IsDodge));
    }

    [Fact(DisplayName = "有利な状態は自身にだけ付与すること")]
    public void Use08()
    {
        var randoms = new ScenarioRandoms();
        var skill = new StateSkill(TestSkills.CreateDto().ToDefinition(), TestStatus.CreatePowerUp(),
            new BattleSystem(randoms), randoms);
        var actor = TestMonsters.Create();
        var enemy = TestMonsters.Create();

        skill.Use([enemy], actor, new BattleLogger());

        Assert.Equal(CStateType.POWERUP.Value, Assert.Single(actor.CurrentStatus()).StateType);
        Assert.Empty(enemy.CurrentStatus());
    }

    [Fact(DisplayName = "行動しないスキルはHP・状態・ログを変えないこと")]
    public void Use09()
    {
        var poison = TestStatus.CreatePoison();
        var actor = TestMonsters.Create(hp: 50, states: [poison]);
        var enemy = TestMonsters.Create();
        var logger = new BattleLogger();
        var skill = new NoMoveSkill(TestSkills.CreateDto().ToDefinition(), new ScenarioRandoms());

        skill.Use([enemy], actor, logger);

        Assert.Equal(50, actor.Hp);
        Assert.Equal(100, enemy.Hp);
        Assert.Same(poison, Assert.Single(actor.CurrentStatus()));
        Assert.Empty(enemy.CurrentStatus());
        Assert.Empty(logger.DumpAll());
    }

    private static IState? AssertStateApplication(
        bool applied, IEnumerable<IState> states, IState template)
    {
        if (!applied)
        {
            Assert.Empty(states);
            return null;
        }

        var state = Assert.Single(states);
        Assert.Equal(template.StateType, state.StateType);
        Assert.NotSame(template, state);
        return state;
    }

    private static int TargetCode(string target) => target switch
    {
        "single" => CTarget.ENEMY_RANDOM.Value,
        "all" => CTarget.ENEMY_ALL.Value,
        "random" => CTarget.ENEMY_RANDOM_OR_ALL.Value,
        _ => throw new ArgumentOutOfRangeException(nameof(target))
    };
}
