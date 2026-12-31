using CSLib.Lib;
using Domain.Battle.Log;
using Domain.Battle;
using Domain.Battle.Monster;

namespace Domain.Battle.Skill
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
        public RateDamageSkill(SkillDefinition definition, BattleSystem battleSystem, IRandoms randoms)
            : base(definition, randoms)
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
