using CSLib.Const;
using PrivateApi.Common._Log;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain._Monster._State;
using PrivateApi.Domain.DTO;
using System.Diagnostics;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Domain
{
    public class IMonsterTest
    {
        [Fact(DisplayName = "Move：HPが0の場合、スキルを使用しないこと")]
        public void Move01()
        {
            TestSkill skill = TestSkills.CreateTestSkill();
            IMonster monster = TestMonsters.Create(hp: 0, skills: [skill]);
            BattleLogger logger = new BattleLogger();

            monster.Move([TestMonsters.Create()], logger);

            Assert.Equal(0, skill.UseCount);
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "Move：攻撃対象が存在しない場合、行動しないこと")]
        public void Move02()
        {
            TestSkill skill = TestSkills.CreateTestSkill();
            IMonster monster = TestMonsters.Create(skills: [skill]);
            BattleLogger logger = new BattleLogger();

            monster.Move([], logger);

            Assert.Equal(0, skill.UseCount);
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "Move：攻撃対象が全員戦闘不能の場合、行動しないこと")]
        public void Move03()
        {
            TestSkill skill = TestSkills.CreateTestSkill();
            IMonster monster = TestMonsters.Create(skills: [skill]);
            BattleLogger logger = new BattleLogger();

            monster.Move([TestMonsters.Create(hp: 0)], logger);

            Assert.Equal(0, skill.UseCount);
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "Move：攻撃スキルの場合、敵を対象に行動すること")]
        public void Move04()
        {
            TestSkill skill = TestSkills.CreateTestSkill();
            IMonster monster = TestMonsters.Create(skills: [skill]);
            IMonster enemy = TestMonsters.Create(monsterId: "test_enemy");

            monster.Move([enemy], new BattleLogger());

            Assert.Equal(1, skill.UseCount);
            Assert.Same(monster, skill.Actor);
            Assert.Same(enemy, Assert.Single(skill.Targets));
        }

        [Fact(DisplayName = "Move：有利なスキルの場合、自身を対象に行動すること")]
        public void Move05()
        {
            TestSkill skill = TestSkills.CreatePositiveTestSkill();
            IMonster monster = TestMonsters.Create(skills: [skill]);
            IMonster enemy = TestMonsters.Create(monsterId: "test_enemy");

            monster.Move([enemy], new BattleLogger());

            Assert.Equal(1, skill.UseCount);
            Assert.Same(monster, skill.Actor);
            Assert.Same(monster, skill.Targets.Single());
            Assert.Single(skill.Targets);
        }

        [Fact(DisplayName = "CurrentSkills：取得済みの一覧に後続の追加が反映されないこと")]
        public void CurrentSkills01()
        {
            ISkill skill = TestSkills.CreateDamage();
            IList<ISkill> skills = new List<ISkill> { skill };
            IMonster monster = TestMonsters.Create(skills: []);
            monster.UpdateSkills(skills);

            IEnumerable<ISkill> snapshot = monster.CurrentSkills();

            skills.Add(TestSkills.CreateDamage(skillId: "test_second_skill"));

            Assert.Same(skill, Assert.Single(snapshot));
        }

        [Fact(DisplayName = "CurrentStatus：取得済みの一覧に後続の状態付与が反映されないこと")]
        public void CurrentStatus01()
        {
            IMonster monster = TestMonsters.Create();
            IEnumerable<IState> snapshot = monster.CurrentStatus();

            monster.AcceptState(TestStatus.CreatePoison(), TestSkills.CreateDamage(), new BattleLogger());

            Assert.Empty(snapshot);
            Assert.Single(monster.CurrentStatus());
        }

        [Fact(DisplayName = "AcceptDamage：ダメージ分だけHPが減少すること")]
        public void AcceptDamage01()
        {
            IMonster monster = TestMonsters.Create(hp: 100);

            monster.AcceptDamage(30);

            Assert.Equal(70, monster.Hp);
        }

        [Fact(DisplayName = "AcceptDamage：残りHPと同じダメージでHPが0になること")]
        public void AcceptDamage02()
        {
            IMonster monster = TestMonsters.Create(hp: 100);

            monster.AcceptDamage(100);

            Assert.Equal(0, monster.Hp);
        }

        [Fact(DisplayName = "AcceptDamage：残りHPを超えるダメージでもHPが0を下回らないこと")]
        public void AcceptDamage03()
        {
            IMonster monster = TestMonsters.Create(hp: 100);

            monster.AcceptDamage(150);

            Assert.Equal(0, monster.Hp);
        }

        [Fact(DisplayName = "AcceptDamage：0ダメージの場合、HPが変化しないこと")]
        public void AcceptDamage04()
        {
            IMonster monster = TestMonsters.Create(hp: 100);

            monster.AcceptDamage(0);

            Assert.Equal(100, monster.Hp);
        }

        [Fact(DisplayName = "AcceptDamage：負のダメージでHPが回復すること")]
        public void AcceptDamage05()
        {
            IMonster monster = TestMonsters.Create(hp: 100);
            monster.AcceptDamage(40);

            monster.AcceptDamage(-20);

            Assert.Equal(80, monster.Hp);
        }

        [Fact(DisplayName = "InitAttack：攻撃力が初期値に戻ること")]
        public void InitAttack01()
        {
            IMonster monster = TestMonsters.Create(attack: 20);
            monster.SetAttack(35);

            monster.InitAttack();

            Assert.Equal(20, monster.Attack);
        }

        [Fact(DisplayName = "InitSpeed：スピードが初期値に戻ること")]
        public void InitSpeed01()
        {
            IMonster monster = TestMonsters.Create();
            int defaultSpeed = monster.Speed;
            monster.SetSpeed(defaultSpeed + 10);

            monster.InitSpeed();

            Assert.Equal(defaultSpeed, monster.Speed);
        }

        [Fact(DisplayName = "InitDodge：回避率が初期値に戻ること")]
        public void InitDodge01()
        {
            IMonster monster = TestMonsters.Create();
            double defaultDodge = monster.Dodge;
            monster.SetDodge(0.5);

            monster.InitDodge();

            Assert.Equal(defaultDodge, monster.Dodge);
        }

        [Fact(DisplayName = "AcceptState：新しい状態が付与されること")]
        public void AcceptState01()
        {
            IMonster monster = TestMonsters.Create();
            IState state = TestStatus.CreatePoison();
            BattleLogger logger = new BattleLogger();

            monster.AcceptState(state, TestSkills.CreateDamage(), logger);

            Assert.Same(state, Assert.Single(monster.CurrentStatus()));
            Assert.Single(logger.DumpAll());
        }

        [Fact(DisplayName = "AcceptState：同種の状態を重複して付与しないこと")]
        public void AcceptState02()
        {
            IState original = TestStatus.CreatePoison();
            IMonster monster = TestMonsters.Create(states: [original]);
            BattleLogger logger = new BattleLogger();

            monster.AcceptState(TestStatus.CreatePoison(), TestSkills.CreateDamage(), logger);

            Assert.Same(original, Assert.Single(monster.CurrentStatus()));
            Assert.Single(logger.DumpAll());
        }

        [Fact(DisplayName = "AcceptState：異なる種類の状態は共存できること")]
        public void AcceptState03()
        {
            IState poison = TestStatus.CreatePoison();
            IState powerUp = TestStatus.CreatePowerUp();
            IMonster monster = TestMonsters.Create(states: [poison]);

            monster.AcceptState(powerUp, TestSkills.CreateDamage(), new BattleLogger());

            Assert.Contains(poison, monster.CurrentStatus());
            Assert.Contains(powerUp, monster.CurrentStatus());
            Assert.Equal(2, monster.CurrentStatus().Count());
        }

        [Fact(DisplayName = "RefreshStatus：状態がない場合は何も解除しないこと")]
        public void RefreshStatus01()
        {
            IMonster monster = TestMonsters.Create();
            BattleLogger logger = new BattleLogger();

            monster.RefreshStatus(logger);

            Assert.Empty(monster.CurrentStatus());
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "RefreshStatus：有効な状態が解除される条件なら解除すること")]
        public void RefreshStatus02()
        {
            IState powerUp = TestStatus.CreatePowerUp(cancelRate: 1.0);
            powerUp.Activation();
            IMonster monster = TestMonsters.Create(attack: 20, states: [powerUp]);
            monster.SetAttack(35);
            BattleLogger logger = new BattleLogger();

            monster.RefreshStatus(logger);

            Assert.Empty(monster.CurrentStatus());
            Assert.Equal(20, monster.Attack);
            Assert.Single(logger.DumpAll());
        }

        [Fact(DisplayName = "RefreshStatus：解除率が0の状態は継続すること")]
        public void RefreshStatus03()
        {
            IState poison = TestStatus.CreatePoison(cancelRate: 0.0);
            IMonster monster = TestMonsters.Create(states: [poison]);
            BattleLogger logger = new BattleLogger();

            monster.RefreshStatus(logger);

            Assert.Same(poison, Assert.Single(monster.CurrentStatus()));
            Assert.True(poison.Activate);
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "RefreshStatus：未有効化の状態は解除せず有効化すること")]
        public void RefreshStatus04()
        {
            IState powerUp = TestStatus.CreatePowerUp(cancelRate: 1.0);
            IMonster monster = TestMonsters.Create(states: [powerUp]);
            BattleLogger logger = new BattleLogger();

            monster.RefreshStatus(logger);

            Assert.Same(powerUp, Assert.Single(monster.CurrentStatus()));
            Assert.True(powerUp.Activate);
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "RefreshStatus：複数の状態から解除対象だけを取り除くこと")]
        public void RefreshStatus05()
        {
            IState cancelled = TestStatus.CreatePoison(cancelRate: 1.0);
            IState retained = TestStatus.CreatePowerUp(cancelRate: 0.0);
            retained.Activation();
            IMonster monster = TestMonsters.Create(states: [cancelled, retained]);

            monster.RefreshStatus(new BattleLogger());

            Assert.Same(retained, Assert.Single(monster.CurrentStatus()));
        }

        [Fact(DisplayName = "StateImpact：状態がない場合はHP・攻撃力が変化しないこと")]
        public void StateImpact01()
        {
            IMonster monster = TestMonsters.Create(hp: 100, attack: 20);
            BattleLogger logger = new BattleLogger();

            monster.StateImpact(logger);

            Assert.Equal(100, monster.Hp);
            Assert.Equal(20, monster.Attack);
            Assert.Empty(logger.DumpAll());
        }

        [Fact(DisplayName = "StateImpact：付与されている複数の状態の効果を受けること")]
        public void StateImpact02()
        {
            IMonster monster = TestMonsters.Create(
                hp: 100,
                attack: 20,
                states: [TestStatus.CreatePoison(), TestStatus.CreatePowerUp()]);

            monster.StateImpact(new BattleLogger());

            Assert.Equal(90, monster.Hp);
            Assert.Equal(35, monster.Attack);
        }

        [Fact(DisplayName = "IsMoveAble：状態異常がない場合、行動可能であること")]
        public void IsMoveAble01()
        {
            IMonster monster = TestMonsters.Create();

            Assert.True(monster.IsMoveAble());
        }

        [Fact(DisplayName = "IsMoveAble：行動を妨げない毒状態では行動可能であること")]
        public void IsMoveAble02()
        {
            IMonster monster = TestMonsters.Create(states: [TestStatus.CreatePoison()]);

            Assert.True(monster.IsMoveAble());
        }

        [Fact(DisplayName = "IsMoveAble：睡眠状態が含まれる場合、行動不能であること")]
        public void IsMoveAble03()
        {
            IState sleep = new Sleep("睡眠", "眠", CStateType.SLEEP.Value, 0.0, new FixedRandoms());
            IMonster monster = TestMonsters.Create(states: [TestStatus.CreatePoison(), sleep]);

            Assert.False(monster.IsMoveAble());
        }

        
    }
}
