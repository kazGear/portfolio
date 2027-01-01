using CSLib.Database;
using Repository.User.Sql;

namespace Repository.User;

public sealed class UserRepository(IDatabase database)
{
    public async Task<UserRow?> SelectUserOne(string loginId)
    {
        var parameters = new { login_id = loginId };
        var users = await database.Select<UserRow>(UserSQL.SelecUserInfo(loginId), parameters);

        return users.SingleOrDefault();
    }

    public Task<IEnumerable<UserRow>> SelectRegisteredUsers()
        => database.Select<UserRow>(UserSQL.SelecUserInfo());

    public async Task<UserRow?> SelectLoginUser(string loginId)
    {
        var parameters = new { login_id = loginId };
        var users = await database.Select<UserRow>(UserSQL.SelectLoginUser(), parameters);

        return users.SingleOrDefault();
    }

    public async Task<UserRow?> SelectAuthenticationUser(string loginId)
    {
        var parameters = new { login_id = loginId };
        var users = await database.Select<UserRow>(AuthSQL.SelectLoginUser(), parameters);

        return users.SingleOrDefault();
    }

    public Task InsertUser(string loginId, string passwordHash, string dispName, string dispShortName)
    {
        var parameters = new
        {
            login_id = loginId,
            disp_name = dispName,
            disp_short_name = dispShortName,
            password = passwordHash
        };

        return database.Execute(UserSQL.InsertUser(), parameters);
    }

    public Task InsertStartUpMonster(string loginId, string itemId)
    {
        var parameters = new { user_id = loginId, item_id = itemId, not_use_this = false };

        return database.Execute(UserSQL.InsertStartUpMonsters(), parameters);
    }

    public Task RestartAsPlayer(string loginId)
        => database.Execute(UserSQL.RestartAsPlayer(), new { login_id = loginId });

    public async Task<LittleRow<int>> SelectMonsterCount(string loginId)
    {
        var parameters = new { login_id = loginId };
        var counts = await database.Select<LittleRow<int>>(UserSQL.SelectMonsterCount(), parameters);

        return counts.First();
    }

    public Task InsertUsableStore(string loginId)
        => database.Execute(UserSQL.InsertUsableStore(), new { login_id = loginId });

    public Task Purchase(string loginId, int cashAfterPurchase)
        => database.Execute(UserSQL.Purchase(), new { login_id = loginId, cash = cashAfterPurchase });

    public Task UpdateUserResults(
        string loginId, int wins, int losses, decimal cash, decimal winsGetCash, int lossesLostCash)
    {
        var parameters = new
        {
            login_id = loginId,
            wins,
            losses,
            cash,
            wins_get_cash = winsGetCash,
            losses_lost_cash = lossesLostCash
        };

        return database.Execute(UserSQL.InsertUserResult(), parameters);
    }
}
