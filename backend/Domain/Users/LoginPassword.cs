using System.ComponentModel.DataAnnotations;

namespace Domain.Users
{
    public class LoginPassword
    {
        public string Value { get; }

        public LoginPassword(string value)
        {
            const int minLength = 4;

            if (value.Length < minLength)
                throw new ValidationException(
                    $"ログインパスワードは{minLength}文字以上で設定してください。>>> {value}");

            Value = value.Trim();
        }
    }
}
