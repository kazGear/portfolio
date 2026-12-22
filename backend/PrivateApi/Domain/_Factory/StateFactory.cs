using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Domain._Monster._State;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Factory
{
    /// <summary>
    /// スキル生成クラス
    /// </summary>
    public class StateFactory
    {
        private IEnumerable<CodeDTO> _codeEntities;
        private readonly IRandoms _randoms;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StateFactory(IEnumerable<CodeDTO> codeEntities, IRandoms randoms)
        {
            // 状態コード取得
            _codeEntities = codeEntities;
            _randoms = randoms;
        }

        /// <summary>
        /// 状態オブジェクトを作成（状態コードより）
        /// </summary>
        public IState Create(int stateCode)
        {
            CodeDTO param = _codeEntities.Where(e => e.Value == stateCode).Single();

            if (stateCode == CStateType.NONE.Value)
                return new None(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.POISON.Value)
                return new Poison(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.DEADLY_POISON.Value)
                return new DeadlyPoison(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.SLEEP.Value)
                return new Sleep(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.CHARM.Value)
                return new Charm(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.SLOW.Value)
                return new Slow(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.POWERUP.Value)
                return new PowerUp(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.DODGEUP.Value)
                return new DodgeUp(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.CRITICALUP.Value)
                return new CriticalUp(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else if (stateCode == CStateType.AUTOHEAL.Value)
                return new AutoHeal(
                    param.Name, param.ShortName, param.Value, param.Param3, _randoms);

            else
                throw new Exception("存在しない状態コードです。");
        }
        /// <summary>
        /// 状態オブジェクトを作成（DTOより）
        /// </summary>
        public IState Create(int stateCode, StateDTO dto)
        {
            CodeDTO param = _codeEntities.Where(e => e.Value == stateCode).Single();

            if (stateCode == CStateType.NONE.Value)
                return new None(dto, _randoms);

            else if (stateCode == CStateType.POISON.Value)
                return new Poison(dto, _randoms);

            else if (stateCode == CStateType.DEADLY_POISON.Value)
                return new DeadlyPoison(dto, _randoms);

            else if (stateCode == CStateType.SLEEP.Value)
                return new Sleep(dto, _randoms);

            else if (stateCode == CStateType.CHARM.Value)
                return new Charm(dto, _randoms);

            else if (stateCode == CStateType.SLOW.Value)
                return new Slow(dto, _randoms);

            else if (stateCode == CStateType.POWERUP.Value)
                return new PowerUp(dto, _randoms);

            else if (stateCode == CStateType.DODGEUP.Value)
                return new DodgeUp(dto, _randoms);

            else if (stateCode == CStateType.CRITICALUP.Value)
                return new CriticalUp(dto, _randoms);

            else if (stateCode == CStateType.AUTOHEAL.Value)
                return new AutoHeal(dto, _randoms);

            else
                throw new Exception("存在しない状態コードです。");
        }
    }
}
