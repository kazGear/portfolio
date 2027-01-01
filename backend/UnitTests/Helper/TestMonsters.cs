using WebApi.Private.Battles;
using CSLib.Const;
using CSLib.Lib;
using Domain.Battles;
using Domain.Battles.Monsters;
using Domain.Battles.Skills;
using Domain.Battles.Status;
using WebApi.Private.Contracts;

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

            MonsterDto dto = new MonsterDto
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

            return new Monster(dto.ToSetup(), skills, states, battleSystem, randoms);
        }
    }
}
