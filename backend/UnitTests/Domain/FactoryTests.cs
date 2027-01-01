using Repository.Edit;
using Repository.Common;
using Repository.Battle;
using WebApi.Private.Battles;
using Domain.Battles.Factories;
using CSLib.Const;
using WebApi.Private.Edits;
using Domain.Battles;
using Domain.Battles.Skills;
using Domain.Battles.Status;
using WebApi.Private.Contracts;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain;

public class FactoryTests
{
    private readonly FixedRandoms _randoms = new();

    public static TheoryData<int, int, Type> SkillTypes => new()
    {
        { CSkillType.HEAL.Value, CStateType.POISON.Value, typeof(StateSkill) },
        { CSkillType.HEAL.Value, CStateType.NONE.Value, typeof(HealSkill) },
        { CSkillType.ATTACK_RATE.Value, CStateType.NONE.Value, typeof(RateDamageSkill) },
        { CSkillType.DEAD.Value, CStateType.NONE.Value, typeof(DeadSkill) },
        { CSkillType.NOT_MOVE.Value, CStateType.NONE.Value, typeof(NoMoveSkill) },
        { CSkillType.BLOW.Value, CStateType.NONE.Value, typeof(DamageSkill) }
    };

    [Theory(DisplayName = "状態付きスキルを優先し、スキル種別に対応する型を生成すること")]
    [MemberData(nameof(SkillTypes))]
    public void Create01(
        int skillType, int state, Type expected)
    {
        var dto = TestSkills.CreateDto();
        dto.SkillType = skillType;
        dto.StateType = state;
        var factory = new SkillFactory([PoisonCode().ToStatusCode()], new BattleSystem(_randoms), _randoms);

        Assert.IsType(expected, Assert.Single(factory.Create([dto.ToDefinition()])));
    }

    [Fact(DisplayName = "対応しないスキルの組み合わせは例外になること")]
    public void Create02()
    {
        var dto = TestSkills.CreateDto();
        dto.TargetType = -1;
        var factory = new SkillFactory([], new BattleSystem(_randoms), _randoms);

        Assert.Throws<Exception>(() => factory.Create([dto.ToDefinition()]));
    }

    [Fact(DisplayName = "モンスターIDに対応するスキルだけを紐付けること")]
    public void MappingToMonsterDTO01()
    {
        var first = new MonsterDto { MonsterId = "first" };
        var second = new MonsterDto { MonsterId = "second" };
        var skillA = new SkillRow { SkillId = "strike" };
        var skillB = new SkillRow { SkillId = "heal" };
        MonsterSkillRow[] links =
        [
            new() { MonsterId = "second", SkillId = "heal" },
            new() { MonsterId = "first", SkillId = "strike" }
        ];

        var mapped = BattleModelMapper
            .MappingToMonsterDto([first, second], [skillA, skillB], links).ToArray();

        Assert.Same(skillA, Assert.Single(mapped[0].Skills));
        Assert.Same(skillB, Assert.Single(mapped[1].Skills));
        Assert.All(mapped, monster => Assert.Empty(monster.Status));
    }

    [Fact(DisplayName = "戦闘用モンスターを復元して能力値・スキル・状態をDTOに戻せること")]
    public void CreateBattleMonsters01()
    {
        var dto = new MonsterDto(TestMonsters.Create(hp: 45, maxHp: 100, dodge: 0.1))
        {
            Attack = 20, Speed = 7, Dodge = 0.2,
            Skills = [TestSkills.CreateDto()],
            Status = [new StateDto(TestStatus.CreatePoison(0.25)) { Activate = true }]
        };
        var factory = CreateMonsterFactory();

        var monster = Assert.Single(factory.CreateBattleMonsters(
            [dto.ToSetup()], [PoisonCode().ToStatusCode()]));
        var roundTrip = Assert.Single(BattleModelMapper.ConvertToDto([monster]));

        Assert.Equal(dto.MonsterId, roundTrip.MonsterId);
        Assert.Equal((45, 100), (roundTrip.Hp, roundTrip.MaxHp));
        Assert.Equal((20, 10, 7, 7), (roundTrip.Attack, roundTrip.DefaultAttack,
            roundTrip.Speed, roundTrip.DefaultSpeed));
        Assert.Equal((0.2, 0.1), (roundTrip.Dodge, roundTrip.DefaultDodge));
        Assert.IsType<DamageSkill>(Assert.Single(monster.CurrentSkills()));
        Assert.IsType<Poison>(Assert.Single(monster.CurrentStatus()));
        Assert.Equal(dto.Skills.Single().SkillId, Assert.Single(roundTrip.Skills).SkillId);
        var state = Assert.Single(roundTrip.Status);
        Assert.Equal(dto.Status.Single().StateType, state.StateType);
        Assert.Equal(0.25, state.CancelRate);
        Assert.True(state.Activate);
    }

    [Fact(DisplayName = "同じモンスターの連続行をまとめ、最後のグループも返すこと")]
    public void CreateMonstersWithSkills01()
    {
        EditSkillsRow[] rows =
        [
            EditRow("first", "strike", 10),
            EditRow("first", "kick", 20),
            EditRow("second", "heal", 30)
        ];

        var result = new EditFactory().CreateMonstersWithSkills(rows).ToArray();

        Assert.Equal(["first", "second"], result.Select(row => row.MonsterId));
        Assert.Equal(["strike", "kick"], result[0].SkillIds);
        Assert.Equal([10, 20], result[0].SkillAttacks);
        Assert.Equal(["heal"], result[1].SkillIds);
        Assert.Equal([30], result[1].SkillAttacks);
    }

    private MonsterFactory CreateMonsterFactory() => new(new BattleSystem(_randoms), _randoms);

    private static EditSkillsRow EditRow(string monster, string skill, int attack) => new()
    {
        ItemId = "item_" + monster,
        MonsterId = monster,
        MonsterName = monster,
        WeekName = "なし",
        SkillId = skill,
        SkillAttack = attack
    };

    private static CodeRow PoisonCode() =>
        new() { Value = CStateType.POISON.Value, Name = "毒", ShortName = "毒", Param3 = 0.25 };
}
