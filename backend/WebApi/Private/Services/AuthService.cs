using Repository.User;
using CSLib.Lib;

namespace WebApi.Private.Services
{
    public class AuthService
    {
        private readonly UserRepository _repository;

        public AuthService(UserRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 認証実行 ユーザー検索・パスワード検証
        /// </summary>

        internal async Task<UserRow?> AuthenticateUser(string loginId, string password)
        {
            UserRow? user = await _repository.SelectAuthenticationUser(loginId);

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
