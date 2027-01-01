namespace PrivateApi.Contracts
{
    public class BattleViewModel
    {
        public IEnumerable<MonsterDTO> Monsters { get; set; }
        public IEnumerable<BattleLogDTO> BattleLog { get; set; }
    }
}
