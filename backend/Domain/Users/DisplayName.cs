using System.ComponentModel.DataAnnotations;

namespace Domain.Users
{
    public class DisplayName
    {
        public string Value { get; }

        public DisplayName(string value)
        {
            var trimed = value.Trim();

            if (string.IsNullOrEmpty(trimed))
                throw new ValidationException(
                    $"表示名は１文字以上で設定してください。>>> {trimed}");

            Value = trimed;
        }
    }
}
