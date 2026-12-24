using CSLib.Lib;

namespace UnitTests.Helper
{
    internal class FixedRandoms : IRandoms
    {
        public bool Bool()
        {
            return true;
        }

        public int ChangeInt(int target, double rate)
        {
            return target;
        }

        public double Double(double minValue, double maxValue)
        {
            return 0.0;
        }

        public int Int(int minValue, int maxValue)
        {
            return 0;
        }
    }
}
