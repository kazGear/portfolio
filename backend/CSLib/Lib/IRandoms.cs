namespace CSLib.Lib
{
    public interface IRandoms
    {
        public int RandomInt(int minValue, int maxValue);

        public double RandomDouble(double minValue, double maxValue);

        public int RandomChangeInt(int target, double rate);

        public bool RandomBool();
    }
}
