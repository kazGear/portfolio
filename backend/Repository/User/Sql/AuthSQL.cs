namespace Repository.User.Sql
{
    /// <summary>
    /// SQL文格納クラス
    /// </summary>
    internal static class AuthSQL
    {
        public static string SelectLoginUser()
        {
            string SQL = @"
                SELECT 
                       login_id          AS LoginId
                     , password          AS Password
                     , role              AS Role
                  FROM 
                       m_user
                 WHERE 
                       login_id          = @login_id
                   AND is_login_disabled = FALSE ;
            ";
            return SQL;
        }
    }
}
