using WebApi.Private.Battles;
using CSLib.Const;
using WebApi.Private.Common.Logs;
using Domain.Battles;
using Domain.Battles.Skills;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain;

public class MonsterTests
{
    [Fact(DisplayName = "乱数で指定された位置のスキルを選ぶこと")]
    public void SelectSkill01()
    {
        var second = TestSkills.CreateTestSkill();
        var monster = TestMonsters.Create(
            skills: [TestSkills.CreateTestSkill(), second],
            randoms: new ScenarioRandoms(rolls: [1]));

        Assert.Same(second, monster.SelectSkill());
    }

    [Theory(DisplayName = "通常攻撃と行動なしで異なるメッセージを記録すること")]
    [InlineData(false, "を放った！")]
    [InlineData(true, "...")]
    public void Move01(bool noMove, string expected)
    {
        var dto = TestSkills.CreateDto();
        dto.SkillType = noMove ? CSkillType.NOT_MOVE.Value : CSkillType.BLOW.Value;
        var randoms = new FixedRandoms();
        ISkill skill = noMove ? new NoMoveSkill(dto.ToDefinition(), randoms) : new TestSkill(dto);
        var monster = TestMonsters.Create(skills: [skill]);
        var logger = new BattleLogger();

        monster.Move([monster, TestMonsters.Create(monsterId: "enemy")], logger);

        var entry = Assert.Single(logger.DumpAll(), item => item.Message.Contains(expected));
        Assert.Empty(entry.TargetMonsterId);
        Assert.Contains(skill.SkillName, entry.Message);
    }

    [Fact(DisplayName = "有利なスキルの行動ログに自身のIDを記録すること")]
    public void Move02()
    {
        var skill = TestSkills.CreatePositiveTestSkill();
        var monster = TestMonsters.Create(skills: [skill]);
        var logger = new BattleLogger();

        monster.Move([monster, TestMonsters.Create(monsterId: "enemy")], logger);

        var entry = Assert.Single(logger.DumpAll(), item => item.Message.Contains(skill.SkillName));
        Assert.Equal(monster.MonsterId, entry.TargetMonsterId);
    }

    [Fact(DisplayName = "状態スキルの行動ログに対象IDを入れず、状態は自身に付与すること")]
    public void Move03()
    {
        var randoms = new FixedRandoms();
        var skill = new StateSkill(
            TestSkills.CreateDto().ToDefinition(), TestStatus.CreatePowerUp(), new BattleSystem(randoms), randoms);
        var monster = TestMonsters.Create(skills: [skill]);
        var logger = new BattleLogger();

        monster.Move([monster, TestMonsters.Create(monsterId: "enemy")], logger);

        Assert.Empty(logger.DumpAll().First().TargetMonsterId);
        var applied = Assert.Single(logger.DumpAll(), entry => entry.EnableState);
        Assert.Equal(monster.MonsterId, applied.TargetMonsterId);
    }
}
