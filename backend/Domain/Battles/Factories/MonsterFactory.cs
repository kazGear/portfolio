using CSLib.Lib;
using Domain.Battles;
using Domain.Battles.Monsters;
using Domain.Battles.Skills;
using Domain.Battles.Status;
using BattleMonster = Domain.Battles.Monsters.Monster;

namespace Domain.Battles.Factories
{
    /// <summary>
    /// モンスター生成クラス
    /// </summary>
    public class MonsterFactory
    {
        private readonly BattleSystem _battleSystem;
        private readonly IRandoms _randoms;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public MonsterFactory(BattleSystem battleSystem, IRandoms randoms)
        {
            _battleSystem = battleSystem;
            _randoms = randoms;
        }

        /// <summary>
        /// 戦闘用モンスターオブジェクトを構築
        /// </summary>
        public IEnumerable<IMonster> CreateBattleMonsters(
            IEnumerable<MonsterSetup> monsters,
            IEnumerable<StatusCodeDefinition> codes)
        {
            SkillFactory skillFactory = new SkillFactory(codes, _battleSystem, _randoms);
            StateFactory stateFactory = new StateFactory(codes, _randoms);

            // バトルモンスター構築
            List<IMonster> battleMonsters = [];
            foreach (MonsterSetup m in monsters)
            {
                IEnumerable<ISkill> skills = skillFactory.Create(m.Skills);

                ISet<IState> status = new HashSet<IState>();
                foreach (StatusDefinition state in m.Status)
                {
                    // 同じ状態は追加しない
                    status.Add(stateFactory.Create(state.StateType, state));
                }
                // スキル、ステータスを設定
                IMonster battleMonster = new BattleMonster(m, skills, status, _battleSystem, _randoms);
                battleMonsters.Add(battleMonster);
            }
            return battleMonsters;
        }
    }
}
