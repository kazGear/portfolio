using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Domain._Monster._State;

namespace UnitTests.Helper
{
    internal class TestState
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
    }
}
