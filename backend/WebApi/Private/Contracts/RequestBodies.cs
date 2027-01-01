namespace WebApi.Private.Contracts
{
    public record MonsterReportReq(int monsterTypeId, int sortType, bool isAscOrder);

    public record BattleReportReq(int battleScale, string? from, string? to);

    public record UserRegistReq(string loginId, string password, string dispName, string dispShortName);

    public record MyItemReq(string loginId, string itemId);

    public record LoginReq(string loginId, string password);

    public record ShopItemReq(string loginId, string? selectedShop);

    public record BattleInitReq(string selectMonstersCount, string loginId);

    public record UserResultsReq(string  betMonsterId,
                                 int     betGil,
                                 decimal betRate,
                                 string  winningMonsterId,
                                 string  loginId);
}
