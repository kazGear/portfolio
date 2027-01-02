namespace Repository.Edit
{
    public class EditSkillsRow
    {
        // モンスターステータス


        // TODO バリデーション組み込み
        public string ItemId { get; set; } = null!;

        public string MonsterId { get; set; } = null!;

        public string MonsterName { get; set; } = null!;

        public int Hp { get; set; }

        public int MonsterAttack { get; set; }

        public int Speed { get; set; }

        public string WeekName { get; set; } = null!;

        public string? MySkillId { get; set; }

        public string? SkillId { get; set; }

        public string? SkillName { get; set; }

        public int SkillAttack { get; set; }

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
