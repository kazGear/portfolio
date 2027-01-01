using Repository.Battle;
using WebApi.Private.Battles;
using Domain.Battles.Logs;
using CSLib.Const;
using CSLib.Lib;
using WebApi.Private.Common.Logs;
using Domain.Battles;
using Domain.Battles.Monsters;
using Domain.Battles.Skills;
using WebApi.Private.Contracts;

namespace UnitTests.Helper
{
    internal static class TestSkills
    {
        internal static ISkill CreateDamage(
            int attack = 30,
            double hitRate = 1.0,
            double critical = 0.0,
            string skillId = "test_damage_skill",
            IRandoms? randoms = null)
        {
            randoms ??= new Randoms();
            BattleSystem battleSystem = new BattleSystem(randoms);

            SkillRow dto = CreateDto();
            dto.SkillId = skillId;
            dto.Attack = attack;
            dto.DefaultCritical = critical;
            dto.Critical = critical;
            dto.HitRate = hitRate;

            return new DamageSkill(dto.ToDefinition(), battleSystem, randoms);
        }

        internal static SkillRow CreateDto()
        {
            return new SkillRow
            {
                SkillId = "test_damage_skill",
                SkillName = "テストダメージスキル",
                SkillType = CSkillType.BLOW.Value,
                ElementType = CElement.NONE.Value,
                StateType = CStateType.NONE.Value,
                TargetType = CTarget.ENEMY_RANDOM.Value,
                Attack = 30,
                Weight = 1,
                HitRate = 1,
                EffectTime = 1000
            };
        }

        internal static TestSkill CreateTestSkill()
        {
            return new TestSkill();
        }

        internal static TestSkill CreatePositiveTestSkill()
        {
            return new PositiveTestSkill();
        }
    }


    internal class TestSkill : ISkill
    {
        public int UseCount { get; private set; }
        public IMonster? Actor { get; private set; }
        public IEnumerable<IMonster> Targets { get; private set; } = [];

        public TestSkill()
            : this(new SkillRow
            {
                SkillId = "test_skill",
                SkillName = "テスト用スキル",
                SkillType = CSkillType.BLOW.Value
            })
        {
        }

        public TestSkill(SkillRow dto) : base(dto.ToDefinition(), new FixedRandoms())
        {
        }

        public override void Use(
            IEnumerable<IMonster> monsters,
            IMonster me,
            ILog<BattleMetaData> logger)
        {
            UseCount++;
            Actor = me;
            Targets = monsters.ToList();
        }
    }

    internal class PositiveTestSkill : TestSkill, IPositiveSkill
    {
    }
}
