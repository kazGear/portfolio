using Domain.Battles.Logs;

namespace WebApi.Private.Contracts;

public sealed record BattleLogRes(
    string TargetMonsterId,
    int BeforeHp,
    int ImpactPoint,
    string StateName,
    bool EnableState,
    bool DisableState,
    string SkillId,
    int EffectTime,
    string Message,
    bool IsStop,
    bool IsDodge,
    bool AllLoser,
    bool ExistWinner,
    string WinnerMonsterId,
    string WinnerMonsterName)
{
    public BattleLogRes(BattleMetaData entry)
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
