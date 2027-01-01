namespace Domain.Battles.Skills;

public sealed record SkillDefinition(
    string SkillId,
    string SkillName,
    int SkillType,
    int Attack,
    int ElementType,
    int StateType,
    int TargetType,
    int Weight,
    double DefaultCritical,
    double Critical,
    double HitRate,
    int EffectTime);
