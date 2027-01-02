using System.Text.Json.Serialization;
using Domain.Battles.Skills;

namespace Repository.Battle
{
    /// <summary>
    /// スキルパラメータクラス
    /// </summary>
    public class SkillRow
    {

        public string SkillId { get; set; } = null!;
        
        public string SkillName { get; set; } = null!;

        
        public int SkillType { get; set; }
        
        public int ElementType { get; set; }
        
        public int StateType { get; set; }
        
        public int TargetType { get; set; }
        
        public int Attack { get; set; }
        
        public int Weight { get; set; }

        public double DefaultCritical { get; set; }

        public double Critical { get; set; }

        public double HitRate { get; set; }

        public string? Remarks { get; set; } = string.Empty;

        public int EffectTime { get; set; } = 1000;

        /// <summary>
        /// コンストラクタ
        /// デシリアライズのため必須
        /// </summary>
        public SkillRow() { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SkillRow(ISkill model)
        {
            SkillId = model.SkillId;
            SkillName = model.SkillName;
            SkillType = model.SkillType;
            ElementType = model.ElementType;
            StateType = model.StateType;
            TargetType = model.TargetType;
            Attack = model.Attack;
            Weight = model.Weight;
            DefaultCritical = model.DefaultCritical;
            Critical = model.Critical;
            HitRate = model.HitRate;
            Remarks = "";
        }
    }
}
