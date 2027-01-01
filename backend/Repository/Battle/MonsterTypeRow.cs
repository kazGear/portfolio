using CSLib.Lib;

namespace Repository.Battle
{
    public class MonsterTypeRow
    {
        private string _monsterTypeName = null!;

        public int MonsterTypeId { get; set; }

        public string MonsterTypeName
        { 
            get { return _monsterTypeName; }
            set { _monsterTypeName = Validation.Name(value); } 
        }
    }
}
