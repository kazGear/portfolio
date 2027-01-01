using CSLib.Lib;

namespace Repository.Battle
{
    public class BattleReportRow
    {
        private int _serial;
        private string _monsterId = null!;
        private string _monsterName = null!;

        public int BattleId { get; set; }
        public DateTime BattleEndDate { get; set; }
        public string BattleEndDateStr { get; set; } = null!;
        public TimeSpan BattleEndTime { get; set; }
        public string BattleEndTimeStr { get; set; } = null!;
        public bool IsWin { get; set; }

        public int Serial
        {
            get { return _serial; }
            set { _serial = Validation.BattleReportSerial(value); }
        }

        public string MonsterId
        {
            get { return _monsterId; }
            set { _monsterId = Validation.Id(value); }
        }

        public string MonsterName
        {
            get { return _monsterName; }
            set { _monsterName = Validation.Name(value); }
        }
    }
}
