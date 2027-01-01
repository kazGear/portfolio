using CSLib.Database;
using Repository.User.Sql;

namespace Repository.User;

public sealed class LoginRepository(IDatabase database)
{
    // ユーザの一覧を取得
    public async Task<IEnumerable<IUser>> SelectLoginUsers(string name, string pass)
    {
        object parameters = new
        {
            username = name,
            password = pass
        };

        return await database.Select<IUser>(LoginSQL.SelectUsers(), parameters);
    }
}
