using Repository.Battle;
using Domain.Battles.Monsters;

namespace WebApi.Private.Contracts
{
    /// <summary>
    /// モンスターパラメータクラス
    /// </summary>
    public class MonsterDto
    {
        private int _monsterType;

        public string MonsterId { get; set; } = null!;
       
        public string MonsterName { get; set; } = null!;

        public int MonsterType
        {
            get { return _monsterType; }
            set { _monsterType = value; } 
        }
       
        public int Hp { get; set; }
      
        public int MaxHp { get; set; }

        public int Attack { get; set; }

        public int DefaultAttack { get; set; }

        public int Speed { get; set; }

        public int DefaultSpeed { get; set; }

        public double Dodge { get; set; }

        public double DefaultDodge { get; set; }

        public int Week { get; set; }

        public IEnumerable<SkillRow> Skills { get; set; } = [];

        public IEnumerable<StateDto> Status { get; set; } = [];

        public double BetScore { get; set; }

        public double BetRate { get; set; }

        /// <summary>
        /// コンストラクタ
        /// デシリアライズのため必須
        /// </summary>
        public MonsterDto() { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public MonsterDto(IMonster model)
        {
            MonsterId = model.MonsterId;
            MonsterName = model.MonsterName;
            MonsterType = model.MonsterType;
            Hp = model.Hp;
            MaxHp = model.MaxHp;
            Attack = model.Attack;
            DefaultAttack = model.DefaultAttack;
            Speed = model.Speed;
            DefaultSpeed = model.DefaultSpeed;
            Dodge = model.Dodge;
            DefaultDodge = model.DefaultDodge;
            Week = model.Week;
        }
    }
}
