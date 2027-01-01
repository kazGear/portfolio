namespace Domain.Battles.Status;

public sealed record StatusDefinition(
    string Name, string ShortName, int StateType, double CancelRate, bool Activate);
