using CSLib.Const;
using CSLib.Database;
using Dapper;
using PrivateApi.Domain.DTO;
using PrivateApi.Sql;

namespace PrivateApi.Service
{
    public class BattleReportService
    {
        private readonly IDatabase _posgre;
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BattleReportService(IConfiguration configuration)
        {
            _posgre = new PostgreSQL(ConnectionString.Get(configuration));
        }

        /// <summary>
        /// モンスター種族を取得
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<MonsterTypeRow>> SelectMonsterTypes()
        {
            object parameter = new
            {
                code_id = CCodeType.MONSTER.Value
            };
            string sql = ReportSQL.SelectMonsterTypes();

            return await _posgre.Select<MonsterTypeRow>(sql, parameter); ;
        }

        /// <summary>
        /// モンスター毎のレポートを取得
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<MonsterReportRow>> SelectMonsterReport(int monsterTypeId,
                                                                             int sortType,
                                                                             bool isAscOrder)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("monster_type", monsterTypeId);
            param.Add("sort_type", sortType);
            param.Add("is_asc_order", isAscOrder);

            string SQL = ReportSQL.SelectMonsterReport(monsterTypeId, sortType, isAscOrder);

            IEnumerable<MonsterReportRow> report =
                await _posgre.Select<MonsterReportRow>(SQL, param);

            return report;
        }

        public async Task<IEnumerable<BattleReportRow>> SelectBattleReport(int battleScale,
                                                                           DateTime? dateFrom,
                                                                           DateTime? dateTo)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("battle_scale", battleScale);
            param.Add("from", dateFrom);
            param.Add("to", dateTo);

            string SQL = ReportSQL.SelectBattleReport(battleScale, dateFrom, dateTo);

            IEnumerable <BattleReportRow> report
                = await _posgre.Select<BattleReportRow>(SQL, param);

            return report;
        }
    }
}
