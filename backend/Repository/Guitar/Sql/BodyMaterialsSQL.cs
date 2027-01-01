namespace Repository.Guitar.Sql;

/// <summary>
/// SQL文格納クラス
/// </summary>
internal static class BodyMaterialsSQL
{
    public static string GetBodyMaterials()
    {
        string SQL = @"
                SELECT 
                       'bodyMaterial' AS Category,
                       value          AS Code,
                       name           AS Name
                  FROM
                       m_code
                 WHERE
                       code_id = 'guitar_woods'
              ORDER BY
                       code ASC
                     ;
        ";
        return SQL;
    }
}
