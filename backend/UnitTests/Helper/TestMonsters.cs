using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Domain._GameSystem;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain._Monster._State;
using PrivateApi.Domain.DTO;

namespace UnitTests.Helper
{
    internal static class TestMonsters
    {
        internal static IMonster Create(
            int hp = 100,
            int attack = 10,
            string monsterId = "test_monster",
            IEnumerable<ISkill>? skills = null,
            IEnumerable<IState>? states = null,
            IRandoms? randoms = null,
            int? maxHp = null,
            double dodge = 0,
            int? weakness = null)
        {
            randoms ??= new FixedRandoms();
            BattleSystem battleSystem = new BattleSystem(randoms);

            MonsterDTO dto = new MonsterDTO
            {
                MonsterId = monsterId,
                MonsterName = "テストモンスター",
                MonsterType = 1,
                Hp = hp,
                MaxHp = maxHp ?? hp,
                Attack = attack,
                DefaultAttack = attack,
                Speed = 10,
                DefaultSpeed = 10,
                Dodge = dodge,
                DefaultDodge = dodge,
                Week = weakness ?? CElement.NONE.Value
            };

            skills ??= [TestSkills.CreateDamage(randoms: randoms)];
            states ??= [];

            return new Monster(dto, skills, states, battleSystem, randoms);
        }
    }
}
