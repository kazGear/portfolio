using CSLib.Lib;

namespace Repository.Edit
{
    public class AllSkillRow
    {
        private string _skillId = null!;
        private string _skillName = null!;
        private string _skillTypeName = null!;
        private string _elementName = null!;
        private int _attack;

        public string SkillId
        {
            get {  return _skillId; }
            set { _skillId = Validation.Id(value); }
        }

        public string SkillName
        {
            get { return _skillName; }
            set { _skillName = Validation.Name(value); }
        }

        public string SkillTypeName
        {
            get { return _skillTypeName; }
            set { _skillTypeName = Validation.Name(value); }
        }

        public string ElementName
        {
            get { return _elementName; }
            set { _elementName = Validation.Name(value); }
        }

        public int Attack
        {
            get { return _attack; }
            set { _attack = Validation.Strength(value); }
        }
    }
}
