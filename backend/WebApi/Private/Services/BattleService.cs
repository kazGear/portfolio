using Repository.Common;
using Repository.Battle;
using Domain.Battles.Monsters;
using WebApi.Private.Battles;
using WebApi.Private.Contracts;
using System.Transactions;


namespace WebApi.Private.Services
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
        public async Task<IEnumerable<MonsterDto>> SelectMonsters(string? loginId = null)
        {
            IReadOnlyList<MonsterSetup> monsters = await _battleMonsters.Select(loginId);

            return monsters.Select(BattleModelMapper.ToDto).ToArray();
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
        public async Task InsertBattleResult(IEnumerable<MonsterDto> monsters,
                                             DateTime endDate, 
                                             TimeSpan endTime)
        {
            using (var transaciton = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                int seq = 1;
                foreach (MonsterDto m in monsters)
                {
                    await _battle.InsertBattleResult(endDate, endTime, seq, m.MonsterId, m.Hp > 0);

                    seq++;
                }
                transaciton.Complete();
            }
        }
    }
}
