using CSLib.Lib;

namespace UnitTests.Helper;

internal sealed class ScenarioRandoms(
    int[]? rolls = null,
    double[]? rates = null,
    bool? choice = null,
    Func<int, int>? adjust = null) : IRandoms
{
    private readonly Queue<int> _rolls = new(rolls ?? []);
    private readonly Queue<double> _rates = new(rates ?? []);

    public bool Bool() => choice ?? throw new InvalidOperationException("Unexpected Bool call.");

    public int Int(int minValue, int maxValue)
    {
        var roll = _rolls.Dequeue();
        if (roll < minValue || roll >= maxValue)
        {
            throw new InvalidOperationException("Test roll does not match the requested range.");
        }

        return roll;
    }

    public double Double(double minValue, double maxValue)
    {
        var roll = _rates.Dequeue();
        if (roll < minValue || roll > maxValue)
        {
            throw new InvalidOperationException("Test roll does not match the requested range.");
        }

        return roll;
    }

    public int ChangeInt(int target, double rate) => adjust?.Invoke(target) ?? target;
}
