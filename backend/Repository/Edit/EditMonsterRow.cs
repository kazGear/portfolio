using CSLib.Lib;

namespace Repository.Edit
{
    /// <summary>
    /// モンスターパラメータクラス
    /// </summary>
    public class EditMonsterRow
    {
        private string _monsterId = null!;
        private string _monsterName = null!;
        private int _monsterType;
        private string _monsterTypeName = null!;
        private int _hp;
        private int _attack;
        private int _speed;
        private int _week;
        private string _weekName = null!;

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

        public int MonsterType
        {
            get { return _monsterType; }
            set { _monsterType = value; } // TODO バリデーション
        }

        public string MonsterTypeName
        {
            get { return _monsterTypeName; }
            set { _monsterTypeName = Validation.Name(value); }
        }

        public int Hp
        {
            get { return _hp; }
            set { _hp = Validation.Hp(value); }
        }

        public int Attack
        {
            get { return _attack; }
            set { _attack = Validation.Strength(value); }
        }

        public int Speed
        {
            get { return _speed; }
            set { _speed = Validation.Strength(value); }
        }

        public int Week
        {
            get { return _week; }
            set { _week = Validation.ElementType(value); }
        }

        public string WeekName
        {
            get { return _weekName; }
            set { _weekName = Validation.Name(value); }
        }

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
