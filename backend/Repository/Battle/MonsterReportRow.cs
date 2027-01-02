namespace Repository.Battle
{
    public class MonsterReportRow
    {

        public string MonsterId { get; set; } = null!;

        public string MonsterName { get; set; } = null!;

        public int BattleCount { get; set; }

        public int Wins { get; set; }

        public string WinRate { get; set; } = null!;
    }
}
