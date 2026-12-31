using CSLib.Database;
using CSLib.Lib;
using PrivateApi.Domain.DTO;
using PrivateApi.Sql;

namespace PrivateApi.Service
{
    public class AuthService
    {
        private readonly IDatabase _posgre;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public AuthService(IConfiguration configuration)
        {
            _posgre = new PostgreSQL(ConnectionString.Get(configuration));
        }

        /// <summary>
        /// 認証実行 ユーザー検索・パスワード検証
        /// </summary>

        internal async Task<UserDTO?> AuthenticateUser(string loginId, string password)
        {
            var param = new
            {
                login_id = loginId,
            };

            // ユーザー検索
            IEnumerable<UserDTO?> users = 
                await _posgre.Select<UserDTO>(AuthSQL.SelectLoginUser(), param);

            var user = users.SingleOrDefault();

            if (user == null) return null;

            var isValid = Password.IsValid(user.Password, password);
            if (isValid)
            {
                user.Password = "**********"; // フロントには分からないようにする
                return user;
            }
            return null;
        }
    }
}
