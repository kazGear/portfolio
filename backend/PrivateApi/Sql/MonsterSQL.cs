namespace PrivateApi.Sql
{
    /// <summary>
    /// SQL文格納クラス
    /// </summary>
    public static class MonsterSQL
    {
        public static string SelectMonsterSkill()
        {
            string SQL = @"
                    SELECT
                           monster_id AS MonsterId
                         , skill_id   AS SkillId 
                         , disabled   AS Disabled
                      FROM
                           m_monster_skills ;
                ";
            return SQL;
        }
    }
}
