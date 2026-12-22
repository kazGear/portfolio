using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Monster._State
{
    /// <summary>
    /// 状態異常なしクラス
    /// </summary>
    public class None : IState
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public None(StateDTO dto, IRandoms randoms) : base(dto, randoms) { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public None(
            string name, string shortName, int stateType, double cancelRate, IRandoms randoms)
             : base(name, shortName, stateType, cancelRate, randoms)
        {
            StateType = CStateType.NONE.Value;
        }


        public override IState DeepCopy()
            => new None(
                base.Name, base.ShortName, base.StateType, base.CancelRate, base._randoms);

        public override void DisabledLogging(IMonster monster, ILog<BattleMetaData> logger)
            => throw new NotImplementedException();

        public override void Impact(IMonster monster, ILog<BattleMetaData> logger)
        {
            throw new NotImplementedException();
        }
    }
}
