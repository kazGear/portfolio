using Repository.User;
using CSLib.Const;
using CSLib.Lib;

namespace WebApi.Private.Services
{
    public class UserService(UserRepository repository)
    {
        public Task<UserRow?> SelectUserOne(string loginId)
            => repository.SelectUserOne(loginId);

        public Task<IEnumerable<UserRow>> RegistedSelectUsers()
            => repository.SelectRegisteredUsers();

        public Task<UserRow?> SelectLoginUser(string loginId)
            => repository.SelectLoginUser(loginId);

        public Task InsertUser(string loginId, string password, string dispName, string dispShortName)
        {
            string passwordHash = Password.GetHash(password);

            return repository.InsertUser(loginId, passwordHash, dispName, dispShortName);
        }

        public async Task InsertStartUpMonsters(string loginId)
        {
            foreach (CMonsterType monsterType in CMonsterType.START_UP)
            {
                await repository.InsertStartUpMonster(loginId, monsterType.Value);
            }
        }

        public Task RestartAsPlayer(string loginId)
            => repository.RestartAsPlayer(loginId);

        public Task<LittleRow<int>> SelectMonsterCount(string loginId)
            => repository.SelectMonsterCount(loginId);

        public Task InsertUsableStore(string loginId)
            => repository.InsertUsableStore(loginId);

        public Task Purchase(string loginId, int cashAfterPurchase)
            => repository.Purchase(loginId, cashAfterPurchase);

        public Task UpdateUserResults(bool hit, int betGil, decimal betRate, string loginId)
        {
            int wins = hit ? 1 : 0;
            int losses = hit ? 0 : 1;
            decimal cash = hit ? Math.Floor(betGil * betRate) : -1 * betGil;
            decimal winsGetCash = hit ? Math.Floor(betGil * betRate) : 0;
            int lossesLostCash = hit ? 0 : betGil;

            return repository.UpdateUserResults(loginId, wins, losses, cash, winsGetCash, lossesLostCash);
        }
    }
}
