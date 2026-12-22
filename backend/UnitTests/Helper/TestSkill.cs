using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Domain._GameSystem;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain.DTO;

namespace UnitTests.Helper
{
    internal static class TestSkill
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
}
