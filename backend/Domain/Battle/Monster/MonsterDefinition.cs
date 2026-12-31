using Domain.Battle.Skill;
using Domain.Battle.Status;

namespace Domain.Battle.Monster;

public sealed record MonsterDefinition(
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
    IEnumerable<StatusDefinition> Status);
