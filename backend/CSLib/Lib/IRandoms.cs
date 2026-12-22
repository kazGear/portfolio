namespace CSLib.Lib
{
    public interface IRandoms
    {
        public int Int(int minValue, int maxValue);

        public double Double(double minValue, double maxValue);

        public int ChangeInt(int target, double rate);

        public bool Bool();
    }
}
