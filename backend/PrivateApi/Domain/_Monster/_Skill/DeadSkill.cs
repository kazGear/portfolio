using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain._GameSystem;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Monster._Skill
{
    /// <summary>
    /// 即死スキルクラス
    /// </summary>
    public class DeadSkill : ISkill
    {
        private readonly BattleSystem _battleSystem;

        private static readonly int DEAD_DAMAGE = 999;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DeadSkill(SkillDTO dto, BattleSystem battleSystem, IRandoms randoms)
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

            // 即死確立
            double rate = 1.0 - enemy.Hp / (double)enemy.MaxHp;
            rate = rate < 0.05 ? 0.05 : rate; // 最低でも５％は効く

            double randomVal = base._randoms.Double(0.0, 1.0);
            int deadDamage = 9999;

            if (randomVal <= rate)
            {
                enemy.AcceptDamage(DEAD_DAMAGE);
                logger.Logging(new BattleMetaData(
                    enemy.MonsterId,
                    enemy.Hp,
                    deadDamage,
                    SkillId,
                    EffectTime,
                    $"{enemy.MonsterName}は戦闘不能になった。"));
            }
            else
            {
                logger.Logging(new BattleMetaData(
                    enemy.MonsterId,
                    SkillId,
                    EffectTime,
                    $"{enemy.MonsterName}には効かなかった。"));
            }
        }
    }
}
