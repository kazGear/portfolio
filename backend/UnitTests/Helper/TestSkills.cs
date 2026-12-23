using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain._GameSystem;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain.DTO;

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

            SkillDTO dto = new SkillDTO
            {
                SkillId = skillId,
                SkillName = "テストダメージスキル",
                SkillType = CSkillType.BLOW.Value,
                ElementType = CElement.NONE.Value,
                StateType = CStateType.NONE.Value,
                TargetType = CTarget.ENEMY_RANDOM.Value,
                Attack = attack,
                Weight = 1,
                DefaultCritical = critical,
                Critical = critical,
                HitRate = hitRate,
                EffectTime = 1000
            };

            return new DamageSkill(dto, battleSystem, randoms);
        }
    }


    internal class TestSkill : ISkill
    {
        public int UseCount { get; private set; }
        public IMonster? Actor { get; private set; }
        public IEnumerable<IMonster> Targets { get; private set; } = [];

        public TestSkill()
            : base(new SkillDTO
            {
                SkillId = "test_recording_skill",
                SkillName = "記録用スキル",
                SkillType = CSkillType.BLOW.Value
            }, new FixedRandoms())
        { }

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

    private class PositiveRecordingSkill : TestSkills, IPositiveSkill
    {
    }
}
