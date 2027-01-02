namespace Domain.Battles.Status;

public sealed record StatusSetup(
    string Name,
    string ShortName,
    int StateType,
    double CancelRate,
    bool Activate);
