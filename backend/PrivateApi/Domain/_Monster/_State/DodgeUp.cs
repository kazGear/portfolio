using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Monster._State
{
    /// <summary>
    /// 回避率アップクラス
    /// </summary>
    public class DodgeUp : IState, IPositiveSkill
    {
        private static readonly double DODGE_GAIN = 2.0;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DodgeUp(StateDTO dto, IRandoms randoms) : base(dto, randoms) { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public DodgeUp(
            string name, string shortName, int stateType, double cancelRate, IRandoms randoms)
                : base(name, shortName, stateType, cancelRate, randoms) { }

        public override IState DeepCopy()
            => new DodgeUp(
                base.Name, base.ShortName, base.StateType, base.CancelRate, base._randoms);

        public override void DisabledLogging(IMonster me, ILog<BattleMetaData> logger)
        {
            me.InitDodge();

            logger.Logging(new BattleMetaData(
                me.MonsterId,
                base._disabledState,
                base.ShortName,
                $"{me.MonsterName}の回避力が元に戻った。")
                );
        }

        /// <summary>
        /// 回避力を上昇させる
        /// </summary>
        public override void Impact(IMonster me, ILog<BattleMetaData> logger)
        {
            if (me.Dodge == me.DefaultDodge)
            {
                double gainerDodge = me.Dodge * DODGE_GAIN;
                me.SetDodge(gainerDodge);

                logger.Logging(new BattleMetaData(
                    me.MonsterId,
                    $"{me.MonsterName}の回避力が上昇した！")
                    );
            }
        }
    }
}
