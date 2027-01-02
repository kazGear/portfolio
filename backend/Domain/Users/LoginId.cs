using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.Users
{
    public class LoginId
    {
        public string Value { get; }

        public LoginId(string value)
        {
            var pattern = @"\A[a-zA-Z0-9-_]{4,100}\z";

            if (!Regex.IsMatch(value, pattern))
                throw new ValidationException(
                    $"ログインIDは英数字, -, _ を使用し、" +
                    $"4~100文字に収めてください。>>> {value}");

            Value = value;
        }
    }
}
