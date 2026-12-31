namespace Repository.Battle;

internal sealed class MonsterRow
{
    public string MonsterId { get; set; } = null!;
    public string MonsterName { get; set; } = null!;
    public int MonsterType { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Attack { get; set; }
    public int DefaultAttack { get; set; }
    public int Speed { get; set; }
    public double Dodge { get; set; }
    public double DefaultDodge { get; set; }
    public int Week { get; set; }
    public double BetScore { get; set; }
}
