using CSLib.Const;
using CSLib.Database;
using Domain.Battle.Monster;
using PrivateApi.Battle;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain.DTO;
using PrivateApi.Sql;
using System.Transactions;


namespace PrivateApi.Service
{
    public class BattleService
    {
        private readonly IDatabase _posgre;
        private readonly IBattleMonsterRepository _battleMonsters;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BattleService(IConfiguration configuration, IBattleMonsterRepository battleMonsters)
        {
            _posgre = new PostgreSQL(ConnectionString.Get(configuration));
            _battleMonsters = battleMonsters;
        }

        /// <summary>
        /// モンスターデータ取得
        /// </summary>
        public async Task<IEnumerable<MonsterDTO>> SelectMonsters(string? loginId = null)
        {
            IReadOnlyList<BattleMonsterCandidate> monsters =
                await _battleMonsters.SelectForPlayer(loginId);

            return monsters.Select(BattleModelMapper.ToDTO).ToArray();
        }

        /// <summary>
        /// スキルーデータの読込み
        /// </summary>
        public async Task<IEnumerable<SkillDTO>> SelectSkills()
            => await _posgre.Select<SkillDTO>(SkillSQL.SelectSkill());

        /// <summary>
        /// スキルマップデータの読込み
        /// </summary>
        public async Task<IEnumerable<MonsterSkillDTO>> SelectMonsterSkills()
            => await _posgre.Select<MonsterSkillDTO>(MonsterSQL.SelectMonsterSkill());

        public async Task<IEnumerable<CodeDTO>> SelectStateCode()
        {
            IEnumerable<CodeDTO> codes = await _posgre.Select<CodeDTO>(CodeSQL.SelectCode());
            
            return codes.Where(e => e.CodeId == CCodeType.STATE.Value);

        }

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
                    object parameters = new
                    {
                        battle_end_date = endDate,
                        battle_end_time = endTime,
                        serial = seq,
                        monster_id = m.MonsterId,
                        is_win = m.Hp > 0 ? true : false
                    };

                    string sql = BattleSQL.InsertBattleResult();
                    await _posgre.Execute(sql, parameters);

                    seq++;
                }
                transaciton.Complete();
            }
        }
    }
}
