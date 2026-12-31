using CSLib.Database;
using PrivateApi.Domain.DTO;
using PrivateApi.Sql;

namespace PrivateApi.Service
{
    public class EditService
    {
        private readonly IDatabase _posgre;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        internal EditService(IConfiguration configuration)
        {
            _posgre = new PostgreSQL(ConnectionString.Get(configuration));
        }

        internal async Task<IEnumerable<CodeRow>> FetchDropDown()
            => await _posgre.Select<CodeRow>(EditSQL.FetchDropDown());

        /// <summary>
        /// 編集用モンスターデータ
        /// </summary>
        internal async Task<IEnumerable<EditMonsterRow>> FetchEditMonsters(string loginId)
        {
            var param = new { login_id = loginId };
            return await _posgre.Select<EditMonsterRow>(EditSQL.FetchEditMonsters(), param);
        }

        /// <summary>
        /// モンスターのステータスを設定する
        /// </summary>
        internal async Task UpdateMonsterStatus(IEnumerable<EditMonsterRow> changeMonsters)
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
                await _posgre.Execute(EditSQL.UpdateMonsterStatus(), param);
            }
        }

        /// <summary>
        /// 全モンスターのステータスを初期化する
        /// </summary>
        internal async Task InitAllMonsterStatus()
            => await _posgre.Execute(EditSQL.InitAllMonsterStatus());

        /// <summary>
        /// 全モンスターのスキルを初期化する
        /// </summary>
        internal async Task InitAllMonsterSkills()
            => await _posgre.Execute(EditSQL.InitAllMonsterSkills());

        /// <summary>
        /// 編集用モンスターデータ（スキル付き）を取得
        /// </summary>
        internal async Task<IEnumerable<EditSkillsRow>> FecthEditSkills(string loginId)
        {
            var param = new { login_id = loginId };
            return await _posgre.Select<EditSkillsRow>(EditSQL.FecthEditSkills(), param);
        }

        internal async Task<IEnumerable<AllSkillRow>> FetchAllSkills()
            => await _posgre.Select<AllSkillRow>(EditSQL.FetchAllSkills());

        /// <summary>
        /// モンスターのスキルを変更する
        /// </summary>
        internal async Task UpdateMonsterSkills(IEnumerable<EditSkillsRow> skills)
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
                    await _posgre.Execute(EditSQL.UpdateMonsterSkills(), param);
                }
            }
        }
    }
}
