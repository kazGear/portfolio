using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Common._Log;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain._Monster._State;
using PrivateApi.Domain.DTO;

namespace UnitTests.Helper
{
    internal class TestStatus
    {
        internal static IState CreateNone(
            string name = "state_none",
            string shortName = "",
            int stateType = 0,
            double cancelRate = 1.0,
            IRandoms? randoms = null
            )
        {
            return new None(
                name,
                shortName,
                stateType,
                cancelRate,
                randoms ?? new FixedRandoms()
                );
        }

        internal static IState CreatePoison(double cancelRate = 0.0)
        {
            return new Poison(
                "毒",
                "毒",
                CStateType.POISON.Value,
                cancelRate,
                new FixedRandoms()
                );
        }

        internal static IState CreatePowerUp(double cancelRate = 0.0)
        {
            return new PowerUp(
                "攻撃力UP",
                "攻↑",
                CStateType.POWERUP.Value,
                cancelRate,
                new FixedRandoms()
                );
        }

    }
}
