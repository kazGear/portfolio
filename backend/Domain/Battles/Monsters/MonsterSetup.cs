using Domain.Battles.Skills;
using Domain.Battles.Status;

namespace Domain.Battles.Monsters;

public sealed record MonsterSetup(
    string MonsterId,
    string MonsterName,
    int MonsterType,
    int Hp,
    int MaxHp,
    int Attack,
    int DefaultAttack,
    int Speed,
    double Dodge,
    double DefaultDodge,
    int Week,
    IEnumerable<SkillDefinition> Skills,
    IEnumerable<StatusDefinition> Status)
{
    public double BetScore { get; init; }
}
