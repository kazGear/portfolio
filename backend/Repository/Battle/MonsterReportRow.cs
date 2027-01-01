using CSLib.Lib;

namespace Repository.Battle
{
    public class MonsterReportRow
    {
        private string _monsterId = null!;
        private string _monsterName = null!;
        private int _battleCount;
        private int _wins;

        public string MonsterId
        {
            get { return _monsterId; }
            set {  _monsterId = Validation.Id(value); }
        }

        public string MonsterName
        { 
            get { return _monsterName; }
            set { _monsterName = Validation.Name(value);}
        }

        public int BattleCount
        {
            get { return _battleCount; }
            set { _battleCount = Validation.Count(value); }
        }

        public int Wins
        {
            get { return _wins; }
            set { _wins = Validation.Count(value); }
        }

        public string WinRate { get; set; } = null!;
    }
}
