namespace Repository.Guitar.Sql;

/// <summary>
/// SQL文格納クラス
/// </summary>
internal static class MakersSQL
{
    public static string GetMakers()
    {
        string SQL = @"
                SELECT 
                       'maker' AS Category,
                       value   AS Code,
                       name    AS Name
                  FROM
                       m_code
                 WHERE
                       code_id = 'guitar_makers'
              ORDER BY
                       Name ASC
                     ;
        ";
        return SQL;
    }
}
