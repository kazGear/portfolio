namespace Domain.Battle.Monster;

public interface IMonsterRepository
{
    Task<IReadOnlyList<MonsterSetup>> Select(string? loginId);
}
