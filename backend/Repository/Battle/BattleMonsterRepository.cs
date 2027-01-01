using CSLib.Database;
using Domain.Battles.Monsters;
using Repository.Battle.Sql;

namespace Repository.Battle;

public sealed class BattleMonsterRepository(IDatabase database) : IMonsterRepository
{
    public async Task<IReadOnlyList<MonsterSetup>> Select(string? loginId)
    {
        var parameters = new { login_id = loginId };
        IEnumerable<MonsterRow> rows = await database.Select<MonsterRow>(BattleMonsterSQL.SelectMonsters(), parameters);

        return rows.Select(Mapping).ToArray();
    }

    private static MonsterSetup Mapping(MonsterRow row)
    {
        return new MonsterSetup(
            row.MonsterId,
            row.MonsterName,
            row.MonsterType,
            row.Hp,
            row.MaxHp,
            row.Attack,
            row.DefaultAttack,
            row.Speed,
            row.Dodge,
            row.DefaultDodge,
            row.Week,
            [],
            []
            )
        {
            BetScore = row.BetScore
        };
    }
}
