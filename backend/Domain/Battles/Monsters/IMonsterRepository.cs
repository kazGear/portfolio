namespace Domain.Battles.Monsters;

public interface IMonsterRepository
{
    Task<IReadOnlyList<MonsterSetup>> Select(string? loginId);
}
