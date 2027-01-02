using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebApi.Private.Contracts
{
    public record MonsterReportReq(int monsterTypeId, int sortType, bool isAscOrder);

    public record BattleReportReq(int battleScale, string? from, string? to);

    public record UserRegistReq(
        [Required, StringLength(100)]
        string loginId,

        [Required]
        [RegularExpression(
            @"[a-zA-Z0-9-_]{4,}",
            ErrorMessage = "パスワードは英数字, -, _ を使用し4文字以上で入力してください。")]
        string password,

        [Required, StringLength(100)]
        string dispName,

        [Required, MinLength(1), MaxLength(5)]
        string dispShortName);

    public record MyItemReq(
        [Required, StringLength(100)]
        string loginId,

        [Required, StringLength(20)]
        string itemId);

    public record LoginReq(string loginId, string password);

    public record ShopItemReq(string loginId, string? selectedShop);

    public record BattleInitReq(string selectMonstersCount, string loginId);

    public record UserResultsReq(
        [Required, StringLength(10)]
        string betMonsterId,

        [property: JsonRequired]
        [Range(0, int.MaxValue)]
        int betGil,

        [Range(typeof(decimal), "0", "79228162514264337593543950335",
            MinimumIsExclusive = true)]
        decimal betRate,

        [Required, StringLength(10)]
        string winningMonsterId,

        [Required, StringLength(100)]
        string loginId);
}
