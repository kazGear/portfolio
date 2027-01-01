namespace Repository.Guitar.Sql;

/// <summary>
/// SQL文格納クラス
/// </summary>
internal static class ColorsSQL
{
    public static string GetColors()
    {
        string SQL = @"
                SELECT 
                       'color' AS Category,
                       value   AS Code,
                       name    AS Name
                  FROM
                       m_code
                 WHERE
                       code_id = 'guitar_colors'
              ORDER BY
                       Name ASC
                     ;
        ";
        return SQL;
    }
}
