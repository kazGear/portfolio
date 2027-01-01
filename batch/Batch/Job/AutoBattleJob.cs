using Repository.Batch;
using Repository.Common;
using WebApi.Private.Battles;
using Domain.Battles.Logs;
using CSLib.Const;
using CSLib.Database;
using CSLib.Lib;
using Microsoft.Extensions.Configuration;
using WebApi.Private.Common.Logs;
using Domain.Battles.Factories;
using Domain.Battles;
using Domain.Battles.Monsters;
using Domain.Battles.Status;
using WebApi.Private.Contracts;
using WebApi.Private.Services;
using Repository.Battle;
using System.Text;

namespace Batch.Job;

internal static class AutoBattleJob
{
    public static async Task RunAsync(IConfiguration configuration)
    {
        Console.WriteLine("Auto battle start...");

        // 時間計測
        TimeMeasure stopWatch = new TimeMeasure();
        stopWatch.Start();

        using var database = new PostgreSQL(ConnectionString.Get(configuration));

        // batch log
        string batchName            = "AutoBattle";
        BatchLogger _batchLogger    = new BatchLogger(new BatchLogRepository(database));
        BatchConfigRow _batchConfig = await _batchLogger.InsertStartLog(batchName);

        // services
        IMonsterRepository battleMonstersRepository = new BattleMonsterRepository(database);
        BattleService _service         = new BattleService(
            battleMonstersRepository, new BattleRepository(database), new CommonRepository(database));
        IRandoms _random               = new Randoms();
        BattleSystem _battleSystem     = new BattleSystem(_random);
        MonsterFactory _monsterFactory = new MonsterFactory(_battleSystem, _random);
        ILog<BattleMetaData> _logger   = new BattleLogger();

        int battleTimes = 10; // 戦闘回数

        for (int i = 0; i < battleTimes; i++)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;

                /**
                 * モンスタ－用意
                 */

                // モンスターデータ等の読込み
                IReadOnlyList<MonsterSetup> candidates =
                    await battleMonstersRepository.Select("admin");
                IEnumerable<SkillRow> skillsFromDB = await _service.SelectSkills();
                IEnumerable<MonsterSkillRow> monsterSkillsFromDB = await _service.SelectMonsterSkills();

                List<MonsterSetup> monsters = [];
                foreach (MonsterSetup monster in candidates)
                {
                    var skills = monsterSkillsFromDB
                        .Where(link => link.MonsterId == monster.MonsterId)
                        .Select(link => skillsFromDB.Where(skill => skill.SkillId == link.SkillId).Single())
                        .Select(BattleModelMapper.ToDefinition)
                        .ToArray();

                    monsters.Add(monster with { Skills = skills, Status = [] });
                }

                // 参加モンスター（モンスター数はランダム）
                IEnumerable<MonsterSetup> selectedMonsters =
                    _battleSystem.MonsterSelector(monsters, _random.Int(2, 7));

                // 戦闘用モンスターを構築
                IEnumerable<CodeRow> stateCodeFromDB = await _service.SelectStateCode();
                IEnumerable<IMonster> battleMonsters = _monsterFactory.CreateBattleMonsters(
                    selectedMonsters, stateCodeFromDB.Select(BattleModelMapper.ToStatusCode));

                // TODO 未実装 チーム決め
                ((List<IMonster>)battleMonsters).ForEach(e => e.DefineTeam(CTeam.A.Value));

                if (battleMonsters.Where(e => e.Team == (CTeam.UNKNOWN.Value)).Count() > 0)
                {
                    throw new Exception("チーム決めが完了していません。");
                }

                IEnumerable<IMonster> alives = []; // 生き残りモンスター

                /**
                 * 戦闘不能が1人以下になるまで戦う
                 */
                do
                {
                    // 行動順決め
                    IEnumerable<IMonster> orderedMonsters = _battleSystem.ActionOrder(battleMonsters);

                    // モンスタ達のーの行動
                    foreach (IMonster me in orderedMonsters)
                    {
                        // 行動不可
                        if (me.Hp <= 0) continue;

                        // 状態異常の効果
                        me.StateImpact(_logger);

                        // モンスターの行動
                        IList<IMonster> otherMonsters = orderedMonsters.Where(e => e.MonsterId != me.MonsterId).ToList();
                        if (me.IsMoveAble()) me.Move(otherMonsters, _logger);

                        // 状態異常解除
                        IEnumerable<IState> currentStatus = me.CurrentStatus();
                        ISet<IState> changedStatus = new HashSet<IState>();
                        foreach (IState state in currentStatus)
                        {
                            if (!_battleSystem.StateIsDisabled(state))
                                changedStatus.Add(state);
                            else
                                state.DisabledLogging(me, _logger);
                        }
                        me.UpdateStatus(changedStatus);

                        // HP 現状確認
                        foreach (IMonster monster in battleMonsters)
                        {
                            int hp = monster.Hp > 0 ? monster.Hp : 0;
                        }

                        // 勝敗判定
                        alives = battleMonsters.Where(e => e.Hp > 0);
                        IMonster? alive = alives.Count() == 1 ? alives.Single() : null;
                    }
                } while (alives.Count() > 1);

                /**
                 * 戦績の記録
                 */
                IList<MonsterDto> records = [];
                foreach (IMonster monster in battleMonsters)
                {
                    records.Add(new MonsterDto(monster));
                }
                DateTime endDate = DateTime.Now;
                TimeSpan endTime = new TimeSpan(endDate.Ticks);

                await _service.InsertBattleResult(records, endDate, endTime);

                // ログ
                Console.WriteLine($"{i + 1}戦目 終了.");
                Console.WriteLine("-- 参戦モンスター --");
                foreach (IMonster monster in battleMonsters)
                {
                    Console.WriteLine($"{monster.MonsterName}");
                }
                Console.WriteLine("");

                // 間隔を空け再選（最終回は待たない）
                if (i < battleTimes - 1)
                {
                    // 再戦待ち...");
                    await Task.Delay(1000);
                }
            }
            catch (Exception e)
            {
                await _batchLogger.UpdateError(e, _batchConfig);

                Console.WriteLine("batch [AutoBattle] が異常終了しました。");
                Console.WriteLine(e);

                return;
            }
        }
        await _batchLogger.UpdateStatus(_batchConfig, stopWatch.Stop());
        Console.WriteLine($"Finished auto battle.（{battleTimes}戦）");
    }
}
