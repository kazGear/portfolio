using CSLib.Database;
using Repository.Battle.Sql;

namespace Repository.Battle;

public sealed class BattleRepository(IDatabase database)
{
    public Task<IEnumerable<SkillRow>> SelectSkills()
        => database.Select<SkillRow>(SkillSQL.SelectSkill());

    public Task<IEnumerable<MonsterSkillRow>> SelectMonsterSkills()
        => database.Select<MonsterSkillRow>(MonsterSQL.SelectMonsterSkill());

    public Task InsertBattleResult(
        DateTime endDate, TimeSpan endTime, int serial, string monsterId, bool isWin)
    {
        var parameters = new
        {
            battle_end_date = endDate,
            battle_end_time = endTime,
            serial,
            monster_id = monsterId,
            is_win = isWin
        };

        return database.Execute(BattleSQL.InsertBattleResult(), parameters);
    }
}
