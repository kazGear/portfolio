using CSLib.Const;
using CSLib.Lib;
using Domain.Battles.Logs;
using Domain.Battles.Monsters;

namespace Domain.Battles.Status
{
    /// <summary>
    /// 状態異常なしクラス
    /// </summary>
    public class None : IState
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public None(StatusDefinition definition, IRandoms randoms) : base(definition, randoms) { }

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
