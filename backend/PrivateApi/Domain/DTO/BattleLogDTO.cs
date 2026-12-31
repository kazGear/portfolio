using System.Text.Json.Serialization;
using Domain.Battle.Log;

namespace PrivateApi.Domain.DTO;

public sealed record BattleLogDTO(
    [property: JsonPropertyName("TargetMonsterId")] string TargetMonsterId,
    [property: JsonPropertyName("BeforeHp")] int BeforeHp,
    [property: JsonPropertyName("ImpactPoint")] int ImpactPoint,
    [property: JsonPropertyName("StateName")] string StateName,
    [property: JsonPropertyName("EnableState")] bool EnableState,
    [property: JsonPropertyName("DisableState")] bool DisableState,
    [property: JsonPropertyName("SkillId")] string SkillId,
    [property: JsonPropertyName("EffectTime")] int EffectTime,
    [property: JsonPropertyName("Message")] string Message,
    [property: JsonPropertyName("IsStop")] bool IsStop,
    [property: JsonPropertyName("IsDodge")] bool IsDodge,
    [property: JsonPropertyName("AllLoser")] bool AllLoser,
    [property: JsonPropertyName("ExistWinner")] bool ExistWinner,
    [property: JsonPropertyName("WinnerMonsterId")] string WinnerMonsterId,
    [property: JsonPropertyName("WinnerMonsterName")] string WinnerMonsterName)
{
    public BattleLogDTO(BattleMetaData entry)
        : this(
            entry.TargetMonsterId,
            entry.BeforeHp,
            entry.ImpactPoint,
            entry.StateName,
            entry.EnableState,
            entry.DisableState,
            entry.SkillId,
            entry.EffectTime,
            entry.Message,
            entry.IsStop,
            entry.IsDodge,
            entry.AllLoser,
            entry.ExistWinner,
            entry.WinnerMonsterId,
            entry.WinnerMonsterName)
    {
    }
}
