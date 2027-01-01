namespace Repository.Guitar.Sql;

/// <summary>
/// SQL文格納クラス
/// </summary>
internal static class SeriesSQL
{
    public static string GetSeries()
    {
        string SQL = @"
                SELECT
                       'series'   AS Category,
                       max(maker) AS Code,
                       series     AS Name
                  FROM
                       t_guitars
                 WHERE
                       maker = @maker
                   AND series <> ''
              GROUP BY
                       series
              ORDER BY
                       Name ASC
                     ;
        ";
        return SQL;
    }
}
