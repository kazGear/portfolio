namespace Repository.Battle
{
    public class BattleReportRow
    {

        public int BattleId { get; set; }
        public DateTime BattleEndDate { get; set; }
        public string BattleEndDateStr { get; set; } = null!;
        public TimeSpan BattleEndTime { get; set; }
        public string BattleEndTimeStr { get; set; } = null!;
        public bool IsWin { get; set; }

        public int Serial { get; set; }

        public string MonsterId { get; set; } = null!;

        public string MonsterName { get; set; } = null!;
    }
}
