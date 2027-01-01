namespace WebApi.Private.Contracts
{
    public class BattleTurnRes
    {
        public IEnumerable<MonsterDto> Monsters { get; set; }
        public IEnumerable<BattleLogRes> BattleLog { get; set; }
    }
}
