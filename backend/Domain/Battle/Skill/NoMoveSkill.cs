using CSLib.Lib;
using Domain.Battle.Log;
using Domain.Battle.Monster;

namespace Domain.Battle.Skill
{
    /// <summary>
    /// 行動しないスキル
    /// </summary>
    public class NoMoveSkill : ISkill
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public NoMoveSkill(SkillDefinition definition, IRandoms randoms)
                    : base(definition, randoms) { }

        public override void Use(
            IEnumerable<IMonster> monsters,
            IMonster me,
            ILog<BattleMetaData> logger)
        {
            // 何もしない
        }
    }
}
