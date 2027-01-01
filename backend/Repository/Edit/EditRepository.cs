using CSLib.Database;
using Repository.Common;
using Repository.Edit.Sql;

namespace Repository.Edit;

public sealed class EditRepository(IDatabase database)
{
    public async Task<IEnumerable<CodeRow>> FetchDropDown()
        => await database.Select<CodeRow>(EditSQL.FetchDropDown());

    /// <summary>
    /// 編集用モンスターデータ
    /// </summary>
    public async Task<IEnumerable<EditMonsterRow>> FetchEditMonsters(string loginId)
    {
        var param = new { login_id = loginId };
        return await database.Select<EditMonsterRow>(EditSQL.FetchEditMonsters(), param);
    }

    /// <summary>
    /// モンスターのステータスを設定する
    /// </summary>
    public async Task UpdateMonsterStatus(IEnumerable<EditMonsterRow> changeMonsters)
    {
        foreach (EditMonsterRow monster in changeMonsters)
        {
            var param = new
            {
                monster_id = monster.MonsterId,
                monster_name = monster.AfterName,
                hp = monster.AfterHp,
                attack = monster.AfterAttack,
                speed = monster.AfterSpeed,
                week = monster.AfterWeek
            };
            await database.Execute(EditSQL.UpdateMonsterStatus(), param);
        }
    }

    /// <summary>
    /// 全モンスターのステータスを初期化する
    /// </summary>
    public async Task InitAllMonsterStatus()
        => await database.Execute(EditSQL.InitAllMonsterStatus());

    /// <summary>
    /// 全モンスターのスキルを初期化する
    /// </summary>
    public async Task InitAllMonsterSkills()
        => await database.Execute(EditSQL.InitAllMonsterSkills());

    /// <summary>
    /// 編集用モンスターデータ（スキル付き）を取得
    /// </summary>
    public async Task<IEnumerable<EditSkillsRow>> FecthEditSkills(string loginId)
    {
        var param = new { login_id = loginId };
        return await database.Select<EditSkillsRow>(EditSQL.FecthEditSkills(), param);
    }

    public async Task<IEnumerable<AllSkillRow>> FetchAllSkills()
        => await database.Select<AllSkillRow>(EditSQL.FetchAllSkills());

    /// <summary>
    /// モンスターのスキルを変更する
    /// </summary>
    public async Task UpdateMonsterSkills(IEnumerable<EditSkillsRow> skills)
    {
        foreach (EditSkillsRow skill in skills)
        {
            for (int i = 0; i < skill.MySkillIds.Count(); i++)
            {
                var param = new
                {
                    myskill_id = skill.MySkillIds[i],
                    skill_id = skill.SkillIds[i],
                };
                await database.Execute(EditSQL.UpdateMonsterSkills(), param);
            }
        }
    }
}
