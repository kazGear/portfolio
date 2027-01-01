namespace Repository.User.Sql;

internal static class LoginSQL
{
    public static string SelectUsers() => @"
            SELECT username
              FROM users
             WHERE username   = @username
	               AND password   = @password
	               AND is_invalid = FALSE;
            ";
}
