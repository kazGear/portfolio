using CSLib.Database;
using Domain.Battle.Monster;
using Repository.Battle.Sql;

namespace Repository.Battle;

public sealed class PostgresBattleMonsterRepository(IDatabase database) : IBattleMonsterRepository
{
    public async Task<IReadOnlyList<BattleMonsterCandidate>> SelectForPlayer(string? loginId)
    {
        var parameters = new { login_id = loginId };
        IEnumerable<MonsterRow> rows = await database.Select<MonsterRow>(
            BattleMonsterSQL.SelectMonsters(), parameters);

        return rows.Select(MapToCandidate).ToArray();
    }

    private static BattleMonsterCandidate MapToCandidate(MonsterRow row)
    {
        var monster = new MonsterDefinition(
            row.MonsterId, row.MonsterName, row.MonsterType, row.Hp, row.MaxHp,
            row.Attack, row.DefaultAttack, row.Speed, row.Dodge, row.DefaultDodge,
            row.Week, [], []);

        return new BattleMonsterCandidate(monster, row.BetScore);
    }
}
