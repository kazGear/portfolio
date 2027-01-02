using System.ComponentModel.DataAnnotations;

namespace Domain.Users
{
    public class DisplayShortName
    {
        public string Value { get; }

        public DisplayShortName(string value)
        {
            var trimed = value.Trim();

            if (string.IsNullOrEmpty(trimed))
                throw new ValidationException(
                    $"表示名は１文字以上で設定してください。>>> {trimed}");

            Value = trimed;
        }
    }
}
