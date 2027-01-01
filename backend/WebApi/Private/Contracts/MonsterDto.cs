using CSLib.Lib;
using Repository.Battle;
using Domain.Battles.Monsters;

namespace WebApi.Private.Contracts
{
    /// <summary>
    /// モンスターパラメータクラス
    /// </summary>
    public class MonsterDto
    {
        private string _monsterId;
        private string _monsterName;
        private int _monsterType;
        private int _hp;
        private int _maxHp;
        private int _attack;
        private int _defaultAttack;
        private int _speed;
        private int _defaultSpeed;
        private double _dodge;
        private double _defaultDodge;
        private int _week;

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
            set { _monsterType = value; } 
        }
       
        public int Hp
        {
            get { return _hp; }
            set { _hp = Validation.Hp(value); }
        }
      
        public int MaxHp
        {
            get { return _maxHp; }
            set { _maxHp = Validation.Hp(value); }
        }

        public int Attack
        {
            get { return _attack; }
            set { _attack = Validation.Strength(value); }
        }

        public int DefaultAttack
        {
            get { return _defaultAttack; }
            set { _defaultAttack = Validation.Strength(value); }
        }

        public int Speed
        {
            get { return _speed; }
            set { _speed = Validation.Strength(value); }
        }

        public int DefaultSpeed
        {
            get { return _defaultSpeed; }
            set { _defaultSpeed = Validation.Strength(value); }
        }

        public double Dodge
        {
            get { return _dodge; }
            set { _dodge = Validation.Rate(value); }
        }

        public double DefaultDodge
        {
            get { return _defaultDodge; }
            set { _defaultDodge = Validation.Rate(value); }
        }

        public int Week
        {
            get { return _week; }
            set { _week = Validation.ElementType(value); }
        }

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
