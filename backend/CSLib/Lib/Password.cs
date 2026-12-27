using Microsoft.AspNetCore.Identity;

namespace CSLib.Lib
{
    public class Password
    {
        private static readonly PasswordHasher<object> _hasher = new();

        private static readonly object _userPlaceholder = new(); // hasher が User オブジェクトを要求するが、実装内で使用しない。

        private Password()
        {

        }

        public static string GetHash(string password)
        {
            return _hasher.HashPassword(_userPlaceholder, password);
        }

        public static bool IsValidPassword(string storedPassword, string inputPassword)
        {
            var inputPasswordHash = GetHash(inputPassword);

            var result = _hasher.VerifyHashedPassword(_userPlaceholder, inputPasswordHash, storedPassword);

            return result is PasswordVerificationResult.Success
                or PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
