using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain._GameSystem;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Monster._Skill
{
    /// <summary>
    /// 割合ダメージクラス
    /// </summary>
    public class RateDamageSkill : ISkill
    {
        private readonly BattleSystem _battleSystem;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public RateDamageSkill(SkillDTO dto, BattleSystem battleSystem, IRandoms randoms)
            : base(dto, randoms)
        {
            _battleSystem = battleSystem;
        }

        public override void Use(
            IEnumerable<IMonster> monsters,
            IMonster me,
            ILog<BattleMetaData> logger)
        {
            IMonster enemy = _battleSystem.SelectOneEnemy(monsters);

            // 現HPの割合ダメージ
            double damage = enemy.Hp * (Attack / 100.0);

            logger.Logging(new BattleMetaData(
                enemy.MonsterId,
                enemy.Hp,
                (int)damage,
                SkillId,
                EffectTime,
                $"{enemy.MonsterName}は{(int)damage}のダメージを受けた。")
                );

            enemy.AcceptDamage((int)damage);
        }
    }
}
