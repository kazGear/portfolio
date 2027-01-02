namespace Repository.Edit
{
    /// <summary>
    /// モンスターパラメータクラス
    /// </summary>
    public class EditMonsterRow
    {
        private int _monsterType;

        public string MonsterId { get; set; } = null!;

        public string MonsterName { get; set; } = null!;

        public int MonsterType
        {
            get { return _monsterType; }
            set { _monsterType = value; } // TODO バリデーション
        }

        public string MonsterTypeName { get; set; } = null!;

        public int Hp { get; set; }

        public int Attack { get; set; }

        public int Speed { get; set; }

        public int Week { get; set; }

        public string WeekName { get; set; } = null!;

        public string IsDisabled { get; set; } = null!;

        // 変更後パラメータ

        public string? AfterName { get; set; }
        public int? AfterHp { get; set; }
        public int? AfterAttack { get; set; }
        public int? AfterSpeed { get; set; }
        public int? AfterWeek { get; set; }
        public bool? IsChanged { get; set; }
    }
}
