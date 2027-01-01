using Repository.Battle;
using Microsoft.AspNetCore.Mvc;
using WebApi.Private.Common.Filters;
using CSLib.Lib;
using WebApi.Private.Contracts;

namespace WebApi.Private.Controllers
{
    [SkipAuthActionFilter]
    [ApiController]
    public class BattleReportController : ControllerBase
    {
        private readonly BattleReportRepository _service;

        public BattleReportController(BattleReportRepository service)
        {
            _service = service;
        }

        /// <summary>
        /// 初期処理
        /// </summary>
        [HttpGet("api/battleReport/init")]
        public async Task<IActionResult> Init()
        {
            IEnumerable<MonsterTypeRow> monsterTypes = await _service.SelectMonsterTypes();
            return StatusCode(HttpStatus.OK, monsterTypes);
        }

        /// <summary>
        /// モンスターのレポートを取得
        /// </summary>
        [HttpPost("api/battleReport/monsterReport")]
        public async Task<IActionResult> SelectMonsterReport([FromBody] MonsterReportReq req)
        {
            IEnumerable<MonsterReportRow> report
                = await _service.SelectMonsterReport(req.monsterTypeId, req.sortType, req.isAscOrder);

            // 勝率を算出
            IEnumerable<MonsterReportRow> editedReport = report.Select(e => new MonsterReportRow
            {
                MonsterId   = e.MonsterId,
                MonsterName = e.MonsterName,
                BattleCount = e.BattleCount,
                Wins        = e.Wins,
                WinRate     = (e.Wins / (double)e.BattleCount * 100).ToString("N2") + "%"
            });

            return StatusCode(HttpStatus.OK, editedReport);
        }

        /// <summary>
        /// 戦闘のレポートを取得
        /// </summary>
        [HttpPost("api/battleReport/battleReport")]
        public async Task<IActionResult> SelectBattleReport([FromBody] BattleReportReq req)
        {
            DateTime? dateFrom = string.IsNullOrEmpty(req.from) ? null : DateTime.Parse(req.from);
            DateTime? dateTo   = string.IsNullOrEmpty(req.to) ? null : DateTime.Parse(req.to);

            IEnumerable<BattleReportRow> battleReports
                = await _service.SelectBattleReport(req.battleScale, dateFrom, dateTo);
                
            IEnumerable<BattleReportRow> editedReport = battleReports.Select(e => new BattleReportRow
            {
                BattleId         = e.BattleId,
                BattleEndDateStr = e.BattleEndDate.ToString().Substring(0, 10),
                BattleEndTimeStr = e.BattleEndTime.ToString().Substring(0, 8),
                Serial           = e.Serial,
                MonsterId        = e.MonsterId,
                MonsterName      = e.MonsterName,
                IsWin            = e.IsWin
            });

            return StatusCode(HttpStatus.OK, editedReport);
        }
    }
}
