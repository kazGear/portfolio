using CSLib.Lib;

namespace Repository.Edit
{
    public class EditSkillsRow
    {
        // モンスターステータス

        private string _itemId = null!;
        private string _monsterId = null!;
        private string _monsterName = null!;
        private int _hp;
        private int _monsterAttack;
        private int _speed;
        private string _weekName = null!;
        private int _skillAttack;

        // TODO バリデーション組み込み
        public string ItemId
        {
            get { return _itemId; }
            set {  _itemId = Validation.Id(value); }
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

        public int Hp
        {
            get { return _hp; }
            set { _hp = Validation.Hp(value); }
        }

        public int MonsterAttack
        {
            get { return _monsterAttack; }
            set { _monsterAttack = Validation.Strength(value); }
        }

        public int Speed 
        {
            get { return _speed; }
            set { _speed = Validation.Strength(value); }
        }

        public string WeekName
        {
            get { return _weekName; }
            set { _weekName = Validation.Name(value); }
        }

        public string? MySkillId { get; set; }

        public string? SkillId { get; set; }

        public string? SkillName { get; set; }

        public int SkillAttack
        {
            get { return _skillAttack; }
            set { _skillAttack = Validation.Strength(value); }
        }

        public string? SkillElementName { get; set; }

        public bool IsChanged { get; set; }

        // 各スキル

        public IList<string> MySkillIds { get; set; } = [];

        public IList<string> SkillIds { get; set; } = [];

        public IList<string> SkillNames { get; set; } = [];       

        public IList<int> SkillAttacks { get; set; } = [];

        public IList<string> SkillElementNames { get; set; } = [];
    }
}
