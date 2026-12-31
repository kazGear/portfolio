namespace Domain.Battle.Monster;

public interface IBattleMonsterRepository
{
    Task<IReadOnlyList<BattleMonsterCandidate>> SelectForPlayer(string? loginId);
}
