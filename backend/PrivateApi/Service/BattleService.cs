using Repository.Common;
using Repository.Battle;
using Domain.Battle.Monster;
using PrivateApi.Battle;
using PrivateApi.Domain.DTO;
using System.Transactions;


namespace PrivateApi.Service
{
    public class BattleService
    {
        private readonly IMonsterRepository _battleMonsters;
        private readonly BattleRepository _battle;
        private readonly CommonRepository _common;

        public BattleService(
            IMonsterRepository battleMonsters, BattleRepository battle, CommonRepository common)
        {
            _battleMonsters = battleMonsters;
            _battle = battle;
            _common = common;
        }

        /// <summary>
        /// モンスターデータ取得
        /// </summary>
        public async Task<IEnumerable<MonsterDTO>> SelectMonsters(string? loginId = null)
        {
            IReadOnlyList<MonsterSetup> monsters = await _battleMonsters.Select(loginId);

            return monsters.Select(BattleModelMapper.ToDTO).ToArray();
        }

        /// <summary>
        /// スキルーデータの読込み
        /// </summary>
        public Task<IEnumerable<SkillRow>> SelectSkills()
            => _battle.SelectSkills();

        /// <summary>
        /// スキルマップデータの読込み
        /// </summary>
        public Task<IEnumerable<MonsterSkillRow>> SelectMonsterSkills()
            => _battle.SelectMonsterSkills();

        public Task<IEnumerable<CodeRow>> SelectStateCode()
            => _common.SelectStateCode();

        /// <summary>
        /// 勝敗結果を記録（モンスター）
        /// </summary>
        public async Task InsertBattleResult(IEnumerable<MonsterDTO> monsters,
                                             DateTime endDate, 
                                             TimeSpan endTime)
        {
            using (var transaciton = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                int seq = 1;
                foreach (MonsterDTO m in monsters)
                {
                    await _battle.InsertBattleResult(endDate, endTime, seq, m.MonsterId, m.Hp > 0);

                    seq++;
                }
                transaciton.Complete();
            }
        }
    }
}
