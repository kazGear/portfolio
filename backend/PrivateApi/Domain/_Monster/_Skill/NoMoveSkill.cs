using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Monster._Skill
{
    /// <summary>
    /// 行動しないスキル
    /// </summary>
    public class NoMoveSkill : ISkill
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public NoMoveSkill(SkillDTO dto, IRandoms randoms)
                    : base(dto, randoms) { }

        public override void Use(
            IEnumerable<IMonster> monsters,
            IMonster me,
            ILog<BattleMetaData> logger)
        {
            // 何もしない
        }
    }
}
