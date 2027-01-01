using Repository.Common;
using Repository.Battle;
using WebApi.Private.Battles;
using Domain.Battles.Logs;
using Microsoft.AspNetCore.Mvc;
using WebApi.Private.Common.Logs;
using WebApi.Private.Contracts;
using Domain.Battles.Factories;
using Domain.Battles;
using Domain.Battles.Monsters;
using Microsoft.CodeAnalysis;
using WebApi.Private.Services;
using CSLib.Lib;
using System.Transactions;
using CSLib.Const;

namespace WebApi.Private.Controllers
{
    [ApiController]
    public class BattleController : ControllerBase
    {
        private readonly ILog<BattleMetaData> _logger;
        private readonly BattleService _service;
        private readonly MonsterFactory _monsterFactory;
        private readonly BattleSystem _battleSystem;

        public BattleController(
            BattleService service,
            MonsterFactory monsterFactory,
            BattleSystem battleSystem)
        {
            _logger = new BattleLogger();
            _service = service;
            _monsterFactory = monsterFactory;
            _battleSystem = battleSystem;
        }

        /// <summary>
        /// モンスター情報
        /// </summary>
        [HttpPost("api/battle/monstersInfo")]
        public async Task<IActionResult> MonstersInfo([FromBody] string? loginId)
        {
            if (string.IsNullOrEmpty(loginId)) return StatusCode(HttpStatus.BadRequest);

            IEnumerable<MonsterDto> monsters = await _service.SelectMonsters(loginId);
            return StatusCode(HttpStatus.OK, monsters);
        }

        /// <summary>
        /// 初期処理
        /// </summary>
        [HttpPost("api/battle/init")]
        public async Task<IActionResult> Init([FromBody] BattleInitReq req)
        {
            // モンスターデータ等の読込み
            IEnumerable<MonsterDto> monstersFromDB          = await _service.SelectMonsters(req.loginId);
            IEnumerable<SkillRow> skillsFromDB              = await _service.SelectSkills();
            IEnumerable<MonsterSkillRow> monsterSkillFromDB = await _service.SelectMonsterSkills();

            // モンスターDTO構築
            IEnumerable<MonsterDto> monstersDTO =
                BattleModelMapper.MappingToMonsterDto(monstersFromDB, skillsFromDB, monsterSkillFromDB);

            // 参加モンスター（ランダム）
            IEnumerable<MonsterDto> battleMonsters =
                _battleSystem.MonsterSelector(monstersDTO, int.Parse(req.selectMonstersCount));

            // 賭けレート算出
            BattleModelMapper.SetBetRates(battleMonsters);

            // テスト用モンスターで対戦
            //battleMonsters = UseTestMonsters(monstersDTO);

            return StatusCode(HttpStatus.OK, battleMonsters);
        }

        /// <summary>
        /// テストしたいモンスターを指定する
        /// </summary>
        /// <param name="monstersDTO"></param>
        /// <returns></returns>
        private IEnumerable<MonsterDto> UseTestMonsters(IEnumerable<MonsterDto> monstersDTO)
        {
            IEnumerable<MonsterDto> testMonsters = new List<MonsterDto>()
            {
                //monstersDTO.Where(e => e.MonsterId == CMonster.カーミラクイーン.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.マーマポト.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.パーパポト.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.カーミラ.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.キラービー.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.アサシンバグ.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.ラスターバグ.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.イビルウェポン.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.クロウラー.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.ダースマタンゴ.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.ゴブリン.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.ゴブリンガード.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.ゴブリンロード.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.サハギン.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.プチポセイドン.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.パンプキンボム.VALUE).Single(),
                //monstersDTO.Where(e => e.MonsterId == CMonster.グレネードボム.VALUE).Single(),
                monstersDTO.Where(e => e.MonsterId == CMonster.シェイプシフター.Value).Single(),
                monstersDTO.Where(e => e.MonsterId == CMonster.シャドウゼロ.Value).Single(),
                monstersDTO.Where(e => e.MonsterId == CMonster.シャドウゼロワン.Value).Single(),

            };
            return testMonsters;
        }

        /// <summary>
        /// モンスターたちの行動
        /// </summary>
        [HttpPost("api/battle/nextTurn")]
        public async Task<IActionResult> NextTurn([FromBody] IEnumerable<MonsterDto>? monsters)
        {
            if (monsters == null || monsters.Count() == 0) return StatusCode(HttpStatus.BadRequest); 

            // 戦闘用モンスターを構築
            IEnumerable<CodeRow> codes = await _service.SelectStateCode();
            IEnumerable<IMonster> battleMonsters = _monsterFactory.CreateBattleMonsters(
                monsters.Select(BattleModelMapper.ToSetup),
                codes.Select(BattleModelMapper.ToStatusCode));

            // TODO 未実装 チーム決め
            ((List<IMonster>)battleMonsters).ForEach(e => e.DefineTeam(CTeam.A.Value));
            if (battleMonsters.Where(e => e.Team == CTeam.UNKNOWN.Value).Count() > 0)
            {
                throw new Exception("チーム決めが完了していません。");
            }
            // 行動順決め
            IEnumerable<IMonster> orderedMonsters = _battleSystem.ActionOrder(battleMonsters);

            // モンスターの行動
            foreach (IMonster me in orderedMonsters)
            {
                if (me.Hp <= 0) continue;

                // 誰のターンか
                MessageInfo.WhoseTurn(me, _logger);

                // 状態異常の影響
                me.StateImpact(_logger);

                // モンスターの行動
                IList<IMonster> otherMonsters = orderedMonsters.Where(e => e.MonsterId != me.MonsterId)
                                                               .ToList();
                if (me.IsMoveAble()) me.Move(otherMonsters, _logger);

                // 状態異常解除
                if (me.CurrentStatus().Count() > 0) me.RefreshStatus(_logger);

                _logger.Logging(new BattleMetaData());
            }

            // 勝敗判定
            MessageInfo.BattleResult(battleMonsters, _logger);

            // DTOへ変換
            IEnumerable<MonsterDto> monstersDTO = BattleModelMapper.ConvertToDto(battleMonsters);

            BattleTurnRes model = new BattleTurnRes();
            model.Monsters = monstersDTO;
            model.BattleLog = _logger.DumpMemory().Select(entry => new BattleLogRes(entry)).ToList();

            return StatusCode(HttpStatus.OK, model);
        }

        /// <summary>
        /// 勝敗結果を記録（モンスター）
        /// </summary>
        [HttpPost("api/battle/recordResults")]
        public async Task<IActionResult> RecordResults([FromBody] IEnumerable<MonsterDto>? monsters)
        {
            if (monsters == null || monsters.Count() == 0) return StatusCode(HttpStatus.BadRequest);

            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            { 
                DateTime endDate = DateTime.Now;
                TimeSpan endTime = new TimeSpan(endDate.Ticks);

                await _service.InsertBattleResult(monsters!, endDate, endTime);
                transaction.Complete();

                return StatusCode(HttpStatus.OK, "Insert battle result OK.");
            }
        }
    }
}
