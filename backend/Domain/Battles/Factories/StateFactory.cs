using CSLib.Const;
using CSLib.Lib;
using Domain.Battles.Status;

namespace Domain.Battles.Factories
{
    /// <summary>
    /// スキル生成クラス
    /// </summary>
    public class StateFactory
    {
        private readonly IEnumerable<StatusCodeDefinition> _statusCodes;
        private readonly IRandoms _randoms;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StateFactory(IEnumerable<StatusCodeDefinition> statusCodes, IRandoms randoms)
        {
            // 状態コード取得
            _statusCodes = statusCodes;
            _randoms = randoms;
        }

        /// <summary>
        /// 状態オブジェクトを作成（状態コードより）
        /// </summary>
        public IState Create(int stateCode)
        {
            StatusCodeDefinition param = _statusCodes.Where(e => e.StateType == stateCode).Single();

            if (stateCode == CStateType.NONE.Value)
                return new None(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.POISON.Value)
                return new Poison(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.DEADLY_POISON.Value)
                return new DeadlyPoison(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.SLEEP.Value)
                return new Sleep(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.CHARM.Value)
                return new Charm(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.SLOW.Value)
                return new Slow(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.POWERUP.Value)
                return new PowerUp(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.DODGEUP.Value)
                return new DodgeUp(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.CRITICALUP.Value)
                return new CriticalUp(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else if (stateCode == CStateType.AUTOHEAL.Value)
                return new AutoHeal(
                    param.Name, param.ShortName, param.StateType, param.CancelRate, _randoms);

            else
                throw new Exception("存在しない状態コードです。");
        }
        /// <summary>
        /// 戦闘中の状態を復元
        /// </summary>
        public IState Create(int stateCode, StatusDefinition definition)
        {
            _ = _statusCodes.Where(code => code.StateType == stateCode).Single();

            if (stateCode == CStateType.NONE.Value)
                return new None(definition, _randoms);

            else if (stateCode == CStateType.POISON.Value)
                return new Poison(definition, _randoms);

            else if (stateCode == CStateType.DEADLY_POISON.Value)
                return new DeadlyPoison(definition, _randoms);

            else if (stateCode == CStateType.SLEEP.Value)
                return new Sleep(definition, _randoms);

            else if (stateCode == CStateType.CHARM.Value)
                return new Charm(definition, _randoms);

            else if (stateCode == CStateType.SLOW.Value)
                return new Slow(definition, _randoms);

            else if (stateCode == CStateType.POWERUP.Value)
                return new PowerUp(definition, _randoms);

            else if (stateCode == CStateType.DODGEUP.Value)
                return new DodgeUp(definition, _randoms);

            else if (stateCode == CStateType.CRITICALUP.Value)
                return new CriticalUp(definition, _randoms);

            else if (stateCode == CStateType.AUTOHEAL.Value)
                return new AutoHeal(definition, _randoms);

            else
                throw new Exception("存在しない状態コードです。");
        }
    }
}
